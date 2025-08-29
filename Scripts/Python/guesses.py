import os
import tkinter as tk
from tkinter import filedialog
import pandas as pd
import matplotlib.pyplot as plt

def select_folder():
    root = tk.Tk()
    root.withdraw()
    folder_selected = filedialog.askdirectory(title="Select Participant Folder")
    return folder_selected

def read_data(folder):
    sequence_path = os.path.join(folder, "Sequence.txt")
    answers_path = os.path.join(folder, "Answers.txt")
    
    sequence = pd.read_csv(sequence_path, header=None)
    with open(answers_path, "r") as f:
        answers = [line.strip() for line in f.readlines()]
    
    return sequence, answers

def analyze_data(sequence, answers):
    results = {scale: 0 for scale in sequence[0].unique()}
    total_counts = {scale: 0 for scale in sequence[0].unique()}
    
    for i in range(0, len(answers)):
        scale1, gravity1 = sequence.iloc[i * 2]
        answer = answers[i]
        
        normal_turn = "A" if gravity1 == -9.81 else "B"
        correct = answer == normal_turn
        
        results[scale1] += int(correct)
        total_counts[scale1] += 1
    
    return results, total_counts

def plot_results(results, total_counts):
    scales = sorted(results.keys())
    accuracy = [results[scale] / total_counts[scale] * 100 for scale in scales]
    
    plt.figure(figsize=(10, 5))
    plt.bar(scales, accuracy, width=0.05, color='blue', alpha=0.7)
    plt.xlabel("Scale")
    plt.ylabel("Accuracy (%)")
    plt.title("Correct Guesses per Scale")
    plt.xticks(scales)
    plt.ylim(0, 100)
    plt.show()

def plot_all(folder):
    sequence, answers = read_data(folder)
    results, total_counts = analyze_data(sequence, answers)
    plot_results(results, total_counts)

def main():
    folder = select_folder()
    if not folder:
        print("No folder selected. Exiting.")
        return
    
    sequence, answers = read_data(folder)
    results, total_counts = analyze_data(sequence, answers)
    plot_results(results, total_counts)

if __name__ == "__main__":
    main()