# Load necessary libraries
library(dplyr)
library(ggplot2)

# Define path to RawData folder
raw_data_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/Data/RawData"
output_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/Data/ProcessedData"

# Define capsule reference position
capsule_pos <- c(0.382999986, 0.00999999978, 1.63399994)
target_pos <- c(4.04, 0.42, -0.01)

# Initialize empty dataframe to store all collision and normalized data
all_collisions <- data.frame(x = numeric(0), y = numeric(0), z = numeric(0), size = numeric(0))
all_normalized_positions <- data.frame(norm_x = numeric(0), norm_y = numeric(0), norm_z = numeric(0), size = numeric(0))

# Get list of participant folders
participant_folders <- list.dirs(raw_data_path, recursive = FALSE)

# Load SUS and Background answers
sus_valid <- read.csv(file.path(output_path, "sus_valid.csv"), stringsAsFactors = FALSE)
sus_valid$Participant <- trimws(sus_valid$Participant)

background_valid <- read.delim(file.path(output_path, "background_valid.csv"),
                               sep = ";",
                               header = TRUE,
                               stringsAsFactors = FALSE)
background_valid$PID <- trimws(background_valid$PID)

# Process each participant folder
for (participant_path in participant_folders) {
  
  participant_id <- basename(participant_path)

  row_idx <- which(sus_valid$Participant == participant_id)
  participant_avg <- as.numeric(sus_valid$Average[row_idx])
  
  bg_idx <- which(background_valid$PID == participant_id)
  bg_row <- background_valid[bg_idx[1], , drop = FALSE]
  
  # Read trial configuration (Sequence.txt)
  trials <- read.delim(file.path(participant_path, "Sequence.txt"), header = FALSE, sep = ",")
  colnames(trials) <- c("size", "gravity")
  trials <- trials[1:200, ]
  
  # Read participant responses (Answers.txt)
  responses <- read.delim(file.path(participant_path, "Answers.txt"), header = FALSE, sep = "\t")
  responses <- responses[1:200, , drop = FALSE]
  colnames(responses) <- "response"
  
  # Merge trials and responses
  df <- cbind(trials, responses)
  
  # Process variables
  df$gravity <- ifelse(df$gravity == -9.81, "normal", "movie")
  df$response <- ifelse(df$response == "Y", 1, 0)
  df$size <- as.numeric(df$size)
  df$gravity <- as.factor(df$gravity)
  # Add participant ID
  df$participant_id <- participant_id
  
  # Questionnaire answers
  df$sus_average <- participant_avg
  df$bg_Age <- as.numeric(bg_row$Age)
  df$bg_Gender <- tolower(as.character(bg_row$Gender)) %in% c("true", "t", "1", "yes", "y")
  df$bg_Education <- as.numeric(bg_row$Education)
  df$bg_VR <- as.numeric(bg_row$VR)
  df$bg_Videogames <- as.numeric(bg_row$Videogames)
  
  
  # Read collision data (CollisionCoordinates.txt)
  collisions <- read.delim(file.path(participant_path, "CollisionCoordinates.txt"), header = FALSE, sep = ",")
  collisions <- collisions[, 3:5]  # Extract only x, y, z
  colnames(collisions) <- c("x", "y", "z")
  collisions <- collisions[1:200, ]
  
  # Add the collisions and sizes to the all_collisions dataframe
  all_collisions <- rbind(all_collisions, cbind(collisions, size = df$size))
  
  # Initialize dataframe for normalized positions
  normalized_positions <- data.frame(norm_x = numeric(200), norm_y = numeric(200), norm_z = numeric(200), dist = numeric(200))
  
  # Calculate normalized positions
  for (i in 1:200) {
    collision_pos <- as.numeric(collisions[i, 1:3])  # Get x, y, z
    scale_factor <- df$size[i]  # Get corresponding scale
    normalized_positions[i, 1:3] <- capsule_pos + ((collision_pos - capsule_pos) / scale_factor)
    normalized_positions[i, 4] <- sqrt(sum((normalized_positions[i, 1:3] - target_pos)^2))
  }
  
  # Add the normalized positions and sizes to the all_normalized_positions dataframe
  all_normalized_positions <- rbind(all_normalized_positions, cbind(normalized_positions, size = df$size))
  
  df$distance = normalized_positions[ ,4]
  # Save the processed data for this participant
  saveRDS(df, file.path(output_path, paste0("cleaned_", participant_id, ".rds")))
  
  # Print completion message
  cat("Processed data for", participant_id, "saved in", output_path, "/n")
}

# Plot all unaltered collision coordinates with color based on 'size'
ggplot(data = all_collisions, aes(x = x, y = z, color = size)) +
  geom_point() +
  scale_color_gradient(low = "blue", high = "red") +  # Color scale from blue (small) to red (large)
  geom_point(aes(x = capsule_pos[1], y = capsule_pos[3]), color = "black", size = 3) +  # Capsule marker
  labs(title = "Collision Coordinates",
       x = "X", y = "Z", color = "Size") +
  theme_minimal()

# Plot all normalized collision coordinates with color based on 'size'
ggplot(data = all_normalized_positions, aes(x = norm_x, y = norm_z, color = size)) +
  geom_point() +
  scale_color_gradient(low = "blue", high = "red") +  # Color scale from blue (small) to red (large)
  geom_point(aes(x = capsule_pos[1], y = capsule_pos[3]), color = "black", size = 3) +  # Capsule marker
  labs(title = "Normalized Collision Coordinates",
       x = "Normalized X", y = "Normalized Z", color = "Size") +
  theme_minimal()
