library(lme4)
library(buildmer)
library(dplyr)
library(MuMIn)
library(DHARMa)
library(ggplot2)
library(Matrix)
library(reshape2) 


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
all_data$participant_id <- as.factor(all_data$participant_id)  # Random effect
all_data$sus_average <- as.numeric(all_data$sus_average)
all_data$bg_Age <- as.numeric(all_data$bg_Age)
all_data$bg_Gender <- as.factor(all_data$bg_Gender)
all_data$bg_Education  <- factor(all_data$bg_Education,
                                 levels = as.character(1:7),
                                 ordered = TRUE)

all_data$bg_VR  <- as.integer(all_data$bg_VR)

all_data$bg_Videogames  <- as.integer(all_data$bg_Videogames)


# List of numeric/integer predictors to scale
numeric_vars <- c("size", "sus_average", "bg_Age")

# Scale them (center = mean 0, scale = SD 1)
all_data[numeric_vars] <- lapply(all_data[numeric_vars], function(x) {
  as.numeric(scale(x, center = TRUE, scale = TRUE))
})

################## Model training

hypothesis_vars <- c("gravity", "size")              # central variables
other_vars <- c("sus_average", "bg_Age", "bg_Gender", "bg_VR", "bg_Videogames")
hypothesis_interactions <- paste(hypothesis_vars, collapse = " * ")  
hypothesis_with_others <- paste(
  rep(hypothesis_vars, each = length(other_vars)),
  other_vars,
  sep = ":"
)
other_main <- paste(other_vars, collapse = " + ")

fixed_part <- paste(
  hypothesis_interactions,
  paste(hypothesis_with_others, collapse = " + "),
  other_main,
  sep = " + "
)

# Build formula with random intercept
maximal_formula <- as.formula(paste("response ~", fixed_part, "+ (1 | participant_id)"))
print(maximal_formula)

# Basic model

simple_glmer <- glmer(
  response ~ gravity * size + (1 | participant_id),
  data = all_data,
  family = binomial(link = "logit"),
  control = glmerControl(optimizer = "bobyqa", optCtrl = list(maxfun = 1e5))
)

# Maximal model
maximal_glmer <- glmer(
  formula = maximal_formula,
  data = all_data,
  family = binomial(link = "logit"),
  control = glmerControl(optimizer = "bobyqa", optCtrl = list(maxfun = 1e5))
)

# Quick summary
summary(maximal_glmer)
# Print the correlation matrix 
print(summary(maximal_glmer), correlation = TRUE)


# Fixed effects
fixef(maximal_glmer)

######################## Model comparison


# Maximal model
cov_maximal <- vcov(maximal_glmer)
corr_maximal <- cov2cor(as.matrix(cov_maximal))

# --- Function to plot correlation matrix ---
plot_corr_matrix <- function(corr_matrix, title = "Correlation Matrix") {
  corr_long <- melt(corr_matrix)
  ggplot(corr_long, aes(Var1, Var2, fill = value)) +
    geom_tile() +
    scale_fill_gradient2(low = "blue", high = "red", mid = "white", midpoint = 0, limits = c(-1,1)) +
    theme_minimal() +
    theme(axis.text.x = element_text(angle = 45, hjust = 1)) +
    labs(x = "", y = "", fill = "Correlation", title = title)
}

plot_corr_matrix(corr_maximal, title = "Correlation Matrix - Maximal GLMM")

anova(simple_glmer, intermediate_glmer,  maximal_glmer, test = "Chisq")


# simple model
res_simple <- simulateResiduals(simple_glmer)
plot(res_simple)

# maximal model
res_maximal <- simulateResiduals(maximal_glmer)
plot(res_maximal)


######################## Feature Selection

# Intermediate
intermediate_formula <- response ~ gravity * size + sus_average + bg_Age + bg_Gender + bg_VR + bg_Videogames + (1 | participant_id)

step_int_model <- buildmer(
  intermediate_formula,
  data = all_data,
  family = binomial,
  buildmerControl = list(direction = "backward", crit = "BIC")
)

# Maximal
step_max_model <- buildmer(
  maximal_formula,
  data = all_data,
  family = binomial,
  buildmerControl = list(direction = "backward", crit = "BIC")
)
formula(step_max_model@model)

# Coefficients
summary(step_int_model)

summary(step_max_model)

set.seed(123)  # for reproducibility

##################################

null_model <- glmer(response ~ 1 + (1 | participant_id),
                    data = all_data, family = binomial)

max_formula = maximal_formula

set.seed(123)

bm_forward <- buildmer(
  max_formula,
  data = all_data,
  family = binomial,
  buildmerControl = buildmerControl(
    direction = "forward",  
    crit = "BIC",            
    args = list(             
      control = glmerControl(
        optimizer = "bobyqa",
        optCtrl = list(maxfun = 2e5)  
      )
    )
  )
)

integer_max_backward <- buildmer(
  maximal_formula,
  data = all_data,
  family = binomial,
  buildmerControl = list(
    direction = "backward",
    crit = "BIC")
)

print(maximal_formula)

# Define the ordinal scale (1 to 7)
levels_1_7 <- 1:7

# Convert to ordered factor (ordinal variable)
all_data$bg_VR <- factor(all_data$bg_VR, 
                         levels = levels_1_7, 
                         ordered = TRUE)

all_data$bg_Videogames <- factor(all_data$bg_Videogames, 
                                 levels = levels_1_7, 
                                 ordered = TRUE)

ordinal_max_backward <- buildmer(
  maximal_formula,
  data = all_data,
  family = binomial,
  buildmerControl = list(
    direction = "backward",
    crit = "BIC")
)


print(formula(integer_max_backward@model))
print(formula(ordinal_max_backward@model))

summary(ordinal_max_backward)
summary(integer_max_backward)

anova(integer_max_backward@model, ordinal_max_backward@model, test = "Chisq")
