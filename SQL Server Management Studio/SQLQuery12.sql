USE [POULTRY]
UPDATE PoultryFlocks SET CurrentBirds = OpeningBirds, TotalMortality = 0 WHERE CurrentBirds IS NULL;

