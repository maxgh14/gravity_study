# Analysis Plan
We will analyze the data using two main approaches:

1. Fitting a logistic function to the combined data from all participants to determine the point at which they can no longer distinguish between normal gravity and altered gravity.
2. Predicting participant responses based on their accuracy and the gravity-scale configuration using a mixed-effects logistic regression model.

## Step 1: Data Preparation
We need to aggregate and clean the data from all participants before analysis.

### 1.1 Loading and Merging Data
Each participant has a subfolder containing:

- `Answers.txt` (participant responses: "Y" or "N")
- `Sequence.txt` (trial configurations: scale and gravity)
- `Collisions.txt` (impact coordinates of the thrown ball)

We will:

- Read all participant files from the `RawData` folder.
- Merge `Answers.txt` and `Sequence.txt` (as in your existing script).
- Add `Collisions.txt` to include accuracy data.
- Store participant IDs for later use in mixed-effects modeling.

### 1.2 Data Cleaning and Formatting
- Convert gravity values to categorical labels ("normal" or "movie").
- Convert participant responses into binary format (`1 = "Yes"`, `0 = "No"`).
- Convert size to a numeric variable.
- Compute accuracy, which can be defined as the Euclidean distance between the impact point and the target.

## Step 2: Fitting a Logistic Function (Group-Level Analysis)
Here, we replicate the `quickpsy`-based logistic function fitting from your script to analyze how well participants as a whole can distinguish between normal and altered gravity.

### 2.1 Model Setup
- Fit a logistic function to predict response (`Yes = 1`, `No = 0`) based on size.
- Group the data by gravity condition (normal vs. movie).

### 2.2 Visualization & Interpretation
- Use `quickpsy` to fit and visualize psychometric curves.
- Plot thresholds, showing at what scale participants can no longer reliably distinguish gravity conditions.

## Step 3: Predicting User Responses with a Mixed-Effects Model
We now incorporate collision accuracy into the analysis and model how it influences participants' ability to distinguish between gravity conditions.

### 3.1 Model Setup
Use a mixed-effects logistic regression where:

- Response (`"Yes"/"No"`) is the dependent variable.
- Accuracy (distance to target), scale, and gravity are predictors.
- Participant ID is included as a random effect to account for individual differences.

### 3.2 Model Implementation in R
Fit the mixed-effects logistic regression using `lme4` (`glmer()`) or `brms` for a Bayesian approach.

#### Model formula in R:
```r
library(lme4)

model <- glmer(response ~ collision_accuracy + size + gravity + (1 | participant_id), 
               data = df, 
               family = binomial(link = "logit"))

summary(model)

```
If a Bayesian approach is preferred, use brms with Stan.

## Step 4: Evaluating and Interpreting the Models

### 4.1 Logistic Function (Step 2)
- Determine at what scale participants lose the ability to distinguish normal gravity.

### 4.2 Mixed-Effects Model (Step 3)
- Check if collision accuracy significantly predicts responses.
- Examine individual differences in participant responses.
- Visualize the relationship between accuracy, scale, and probability of responding `"Yes"`.

