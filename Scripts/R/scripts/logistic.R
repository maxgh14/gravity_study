data_path <- "C:/Users/maxga/Documents/Thesis/Thesis/Scripts/RawData/PI01/"

trials <- read.delim(paste(data_path, "Sequence.txt", sep = ""), header=F, sep=",")
responses <- read.delim(paste(data_path, "Answers.txt", sep = ""), header=F, sep="\t")

trials <- trials[1:200,]
responses <- responses[1:200, , drop = FALSE]

df <- cbind(trials, responses)
colnames(df) <- c("size","gravity","response") 

df$gravity <- ifelse(df$gravity==-9.81, "normal", "movie")
df$response <- ifelse(df$response=="Y", 1, 0)

df$size <- as.numeric(df$size)
df$gravity <- as.factor(df$gravity)

library('quickpsy')
fit <- quickpsy(df, size, response, grouping = .(gravity), fun = logistic_fun)
plotcurves(fit)
plotpar(fit)
plotthresholds(fit, geom = 'point')
