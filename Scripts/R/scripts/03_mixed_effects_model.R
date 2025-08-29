# Load necessary libraries
library(dplyr)
library(brms)
library(ggplot2)
library(bayestestR)


# Define path to processed data
data_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/Data/ProcessedData"
models_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/R/models"

# Get list of RDS files
rds_files <- list.files(data_path, pattern = "\\.rds$", full.names = TRUE)

# Load and merge all participant data
all_data <- bind_rows(lapply(rds_files, readRDS))

# Normalize collision accuracy (distance)
max_distance <- max(all_data$distance, na.rm = TRUE)
all_data$distance <- all_data$distance / max_distance  # Scale between 0 and 1

# Ensure variables are correctly formatted
all_data$response <- as.integer(all_data$response)  # Binary outcome (1 = Yes, 0 = No)
all_data$size <- as.numeric(all_data$size)  # Numeric predictor
all_data$gravity <- as.factor(all_data$gravity)  # Categorical predictor
all_data$participant_id <- as.character(all_data$participant_id)  # Random effect

# Full Model
model <- brm(
  response ~ size * gravity + (1 | participant_id),
  data = all_data,
  family = bernoulli(link = "logit"),
  chains = 4,
  iter = 2000,
  warmup = 500,
  cores = 4,
  save_pars = save_pars(all = TRUE),
  control = list(adapt_delta = 0.95)
)

# Gravity-Only Model
model_gravity_only <- brm(
  response ~ gravity + (1 | participant_id), 
  data = all_data, 
  family = bernoulli(link = "logit"),
  chains = 4, 
  iter = 2000, 
  warmup = 500, 
  cores = 4,
  save_pars = save_pars(all = TRUE),
  control = list(adapt_delta = 0.95)
)

# Intercept only

model_null <- brm(
  response ~ 1 + (1 | participant_id),
  data = all_data,
  family = bernoulli(link = "logit"),
  chains = 4, iter = 2000, warmup = 500, cores = 4,
  save_pars = save_pars(all = TRUE),
  control = list(adapt_delta = 0.95)
)

# Exploratory model (includes distance too)
model_exp <- brm(
  response ~ + size * gravity + distance + (1 | participant_id),
  data = all_data,
  family = bernoulli(link = "logit"),
  chains = 4,
  iter = 2000,
  warmup = 500,
  cores = 4,
  save_pars = save_pars(all = TRUE),
  control = list(adapt_delta = 0.95)
)

# Additive model
model_additive <- brm(
  response ~ + size + gravity + (1 | participant_id),
  data = all_data,
  family = bernoulli(link = "logit"),
  chains = 4,
  iter = 2000,
  warmup = 500,
  cores = 4,
  save_pars = save_pars(all = TRUE),
  control = list(adapt_delta = 0.95)
)


# Calculate Bayes factors
bf_full_vs_null <- bayes_factor(model, model_null)$bf
bf_gravity_vs_null <- bayes_factor(model_gravity_only, model_null)$bf
bf_full_vs_gravity <- bayes_factor(model, model_gravity_only)$bf
bf_exp_vs_full <- bayes_factor(model_exp, model)$bf
bf_full_vs_additive <- bayes_factor(model, model_additive)$bf
bf_additive_vs_full <- bayes_factor(model_additive, model)$bf

print(bf_full_vs_null)
print(bf_gravity_vs_null)
print(bf_full_vs_gravity)
print(bf_exp_vs_full)
print(bf_full_vs_additive)
print(bf_additive_vs_full)

# Save the full model for later use
saveRDS(model, file.path(models_path, "full_model.rds"))
saveRDS(model_gravity_only, file.path(models_path, "gravity_only_model.rds"))
saveRDS(model_null, file.path(models_path, "null_model.rds"))
saveRDS(model_exp, file.path(models_path, "exp_model.rds"))
saveRDS(model_additive, file.path(models_path, "additive_model.rds"))

# Summarize results of the full model
summary(model)

summary(model_gravity_only)

summary(model_null)
