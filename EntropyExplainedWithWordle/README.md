
# Wordle Solver using Shannon Entropy

This project applies **information theory** – particularly **entropy** and **Shannon entropy** – to the game Wordle.

## ✨ About

I set out to build a program that solves Wordle.  
It uses **Shannon entropy** to always select the word that provides the highest expected amount of information (on average).

The solver displays the word with the **highest average information gain** (measured in bits).  

- In the **master** branch, the project uses **multithreading** to speed up the calculations (defaults to 16 threads).  
- In the **nonMulti** branch, it runs on a single thread.

## Credits

**Base of this project**:  
[CjDave/Wordle_Console](https://github.com/CjDave/Wordle_Console)  
→ modified to implement Shannon entropy.

**Word list used in this project**:  
[seanpatlan/wordle-words](https://github.com/seanpatlan/wordle-words)