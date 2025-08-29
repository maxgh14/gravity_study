################## Videogames

# raw percentages with linear fits
ggplot(summary_vg, aes(x = bg_Videogames, y = pct_yes, color = gravity, group = gravity)) +
  geom_point(size = 2, alpha = 0.6) +
  geom_line(size = 1, alpha = 0.7) +
  geom_errorbar(aes(ymin = ci_lower, ymax = ci_upper), width = 0.2, alpha = 0.5) +
  geom_smooth(method = "lm", se = FALSE, linetype = "dashed") +  # gray area removed
  scale_color_manual(values = c("movie" = "tomato", "normal" = "steelblue")) +
  labs(
    x = "Videogames Experience",
    y = "Percentage of Positive Responses",
    color = "Gravity Condition",
    title = "Interaction of Videogames and Gravity"
  ) +
  theme_minimal(base_size = 14) +
  theme(legend.position = "top")


############################ AGE

ggplot(summary_age, aes(x = bg_Age, y = pct_yes, color = gravity, group = gravity)) +
  geom_point(size = 2, alpha = 0.6) +
  geom_line(size = 1, alpha = 0.7) +
  geom_errorbar(aes(ymin = ci_lower, ymax = ci_upper), width = 0.2, alpha = 0.5) +
  geom_smooth(method = "lm", se = FALSE, linetype = "dashed") +  # gray area removed
  scale_color_manual(values = c("movie" = "tomato", "normal" = "steelblue")) +
  labs(
    x = "Participant Age",
    y = "Percentage of Positive Responses",
    color = "Gravity Condition",
    title = "Interaction of Age and Gravity on Responses"
  ) +
  theme_minimal(base_size = 14) +
  theme(legend.position = "top")




################# Gender

# Summarise by gravity and bg_Gender
summary_data <- all_data %>%
  group_by(gravity, bg_Gender) %>%
  summarise(
    n_total = n(),
    n_yes = sum(response),
    pct_yes = n_yes / n_total * 100,
    se = sqrt((pct_yes/100 * (1 - pct_yes/100)) / n_total) * 100,  # standard error in %
    ci_lower = pct_yes - 1.96 * se,
    ci_upper = pct_yes + 1.96 * se,
    .groups = "drop"
  )

# Ensure bounds are within 0–100%
summary_data <- summary_data %>%
  mutate(
    ci_lower = pmax(0, ci_lower),
    ci_upper = pmin(100, ci_upper)
  )

# Plot: x = gravity, y = pct_yes, color = bg_Gender
ggplot(summary_data, aes(x = gravity, y = pct_yes, color = bg_Gender, group = bg_Gender)) +
  geom_point(size = 3, position = position_dodge(width = 0.2)) +
  geom_line(size = 1, position = position_dodge(width = 0.2)) +
  geom_errorbar(aes(ymin = ci_lower, ymax = ci_upper), width = 0.1, position = position_dodge(width = 0.2)) +
  geom_smooth(method = "lm", se = FALSE, aes(color = bg_Gender, group = bg_Gender), linetype = "dashed") +
  scale_color_manual(values = c("TRUE" = "steelblue", "FALSE" = "tomato")) +
  labs(
    x = "Gravity Condition",
    y = "Percentage of Positive Responses",
    color = "Participant Gender",
    title = "Interaction of Gravity and Gender on Response"
  ) +
  theme_minimal(base_size = 14) +
  theme(legend.position = "top")

# Compute slopes for each gender
slopes <- summary_data %>%
  group_by(bg_Gender) %>%
  do(model = lm(pct_yes ~ as.numeric(gravity), data = .)) %>%
  summarise(bg_Gender, slope = coef(model)[2])

print(slopes)


################### Size


all_data <- all_data %>%
  mutate(size_bin = cut(size, breaks = 10, include.lowest = TRUE))

#  Summarise percentage of "yes" responses per size_bin and gravity
summary_data <- all_data %>%
  group_by(size_bin, gravity) %>%
  summarise(
    size_mean = mean(size),        # average size in the bin
    n_total = n(),
    n_yes = sum(response),
    pct_yes = n_yes / n_total * 100,
    se = sqrt((pct_yes/100 * (1 - pct_yes/100)) / n_total) * 100,
    ci_lower = pct_yes - 1.96 * se,
    ci_upper = pct_yes + 1.96 * se,
    .groups = "drop"
  ) %>%
  mutate(
    ci_lower = pmax(0, ci_lower),
    ci_upper = pmin(100, ci_upper)
  )

#  Plot: percentage of "yes" vs size, colored by gravity
ggplot(summary_data, aes(x = size_mean, y = pct_yes, color = gravity, group = gravity)) +
  geom_point(size = 3) +
  geom_line(size = 1) +
  geom_errorbar(aes(ymin = ci_lower, ymax = ci_upper), width = 0.05) +
  geom_smooth(method = "lm", se = FALSE, linetype = "dashed") +
  scale_color_manual(values = c("movie" = "tomato", "normal" = "steelblue")) +
  labs(
    x = "Virtual Body Size",
    y = "Percentage of Positive Responses",
    color = "Gravity Condition",
    title = "Interaction of Body Size and Gravity on Responses"
  ) +
  theme_minimal(base_size = 14) +
  theme(legend.position = "top")



