library(brms)
library(ggplot2)
library(tidyr)
library(dplyr)
library(tidyverse)

# Load the brms model from file
model <- readRDS("C:/Users/maxga/Documents/Thesis/Thesis/Scripts/R/models/exp_model.rds")

# Extract posterior samples
posterior <- as_draws_df(model)

# Identify fixed effects (starts with 'b_')
fixed_effects <- names(posterior)[grepl("^b_", names(posterior)) & names(posterior) != "b_Intercept"]


# Manually generate default priors (Normal(0, 10))
prior_samples <- purrr::map_dfc(fixed_effects, ~ rnorm(1000, mean = 0, sd = 10)) %>%
  set_names(fixed_effects)

# Reshape posterior and prior into long format
posterior_long <- posterior %>%
  select(all_of(fixed_effects)) %>%
  pivot_longer(cols = everything(), names_to = "parameter", values_to = "value") %>%
  mutate(type = "Posterior")

prior_long <- prior_samples %>%
  pivot_longer(cols = everything(), names_to = "parameter", values_to = "value") %>%
  mutate(type = "Prior")

# Combine prior and posterior
combined <- bind_rows(posterior_long, prior_long)

# One plot per parameter, with mean and variance added
unique_params <- unique(combined$parameter)

for (param in unique_params) {
  
  # Get the posterior values for the current parameter
  posterior_values <- posterior[[param]]
  
  # Calculate variance and mean for the current parameter
  param_variance <- var(posterior_values)
  param_mean <- mean(posterior_values)
  
  # Create the plot
  p <- combined %>%
    filter(parameter == param) %>%
    ggplot(aes(x = value, fill = type, color = type)) +
    geom_density(alpha = 0.5) +
    theme_minimal() +
    labs(
      title = paste("Ext model. Prior vs Posterior for", param),
      x = "Parameter Value",
      y = "Density"
    ) +
    scale_fill_manual(values = c("skyblue", "pink")) +
    scale_color_manual(values = c("blue", "purple")) +
    theme(legend.position = "bottom") +
    
    # Add variance and mean as labels on the plot
    annotate("text", x = 0.8 * max(posterior_values), y = 0.85 * max(density(posterior_values)$y),
             label = paste("Mean: ", round(param_mean, 3), "\nVariance: ", round(param_variance, 3)),
             color = "black", size = 4, hjust = 0)
  
  # Show the plot
  print(p)
  
  # Optional: save to file
  ggsave(
    filename = paste0("prior_posterior_", param, "_with_mean_variance.png"),
    plot = p,
    width = 6, height = 4, dpi = 300
  )
}
