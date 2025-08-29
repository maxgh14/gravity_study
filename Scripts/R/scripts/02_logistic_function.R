library(dplyr)
library(quickpsy)


# Define processed data path
processed_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/Data/ProcessedData"

# Get list of processed RDS files
rds_files <- list.files(processed_path, pattern = "\\.rds$", full.names = TRUE)

# Load and merge data from all participants
all_data <- do.call(rbind, lapply(rds_files, readRDS))

# Fit logistic function using quickpsy
fit <- quickpsy(all_data, size, response, grouping = .(gravity), fun = logistic_fun)

# Plot psychometric curves
plotcurves(fit)

plotpar(fit)

p1_values <- fit$par %>% filter(parn == "p1") %>% pull(par)
p2_values <- fit$par %>% filter(parn == "p2") %>% pull(par)

# Plot thresholds (size at which participants fail to distinguish gravity)
plotthresholds(fit, geom = 'point')
