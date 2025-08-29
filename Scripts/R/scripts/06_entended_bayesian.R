library(brms)
library(projpred)

set.seed(123)  # reproducibility

# Define the formula
brms_formula <- bf(
  response ~ 1 + gravity + size + gravity:size + 
    gravity:bg_Age + gravity:bg_Gender + sus_average + 
    bg_Age + bg_Gender + bg_VR + bg_Videogames
)install.packages("projpred")


# Fit the model
brms_model <- brm(
  formula = brms_formula,
  data = all_data,
  family = bernoulli(link = "logit"),
  chains = 4,             # number of MCMC chains
  cores = 4,              # parallelization
  iter = 4000,            # iterations per chain (more = better convergence)
  warmup = 1000,          # burn-in
  seed = 123,             # reproducibility
  control = list(adapt_delta = 0.95, max_treedepth = 15) # stabilize sampling
)

# Summarize results
summary(brms_model)

cv <- cv_varsel(brms_model)   # cross-validated variable selection

# Plot variable selection path
plot(cv)

# Get suggested submodel with k predictors
submodel <- get_refmodel(brms_model) %>% 
  project(cv, nv = 5)  # keep top 5 predictors

# Compare predictive performance
summary(submodel)
