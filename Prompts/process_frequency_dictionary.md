# 1. Process frequency list: default form, junk words removal
Help to prepare a dictionary for target [German] language learning app
Process file [D:\git\LanguageApp\Resources.v3\german_freq_dict_50k.txt] ("source file")
Save results to [D:\git\LanguageApp\Resources.v3\german_freq_dict_processed.csv] ("results file")
For each line in the source file, put the word in the default non-conjugated form
Write it to the results file with its frequency
Do it for every word, even if duplicates start to appear

However, filter out:
- random words without sense
- words from other languages slipped into the list and not widely used in the target language
Put the filtered out words into file [D:\git\LanguageApp\Resources.v3\filtered_out.txt]

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes



# 2. Aggregate duplicate words
Aggregate duplicate words with an automatic script
Each word must appear once with the frequency as the sum of frequencies across its duplicates
Sort the aggregated words in descending frequency order
Save results to [D:\git\LanguageApp\Resources.v3\3.german_freq_dict.Aggregated.csv]


# 3. Filter out useless for learning words
Search the dictionary for words not useful in a language learning app:
- rude
- personal names and places (except places related to the target language country)
- words that have no learning value (i.e. "eh", "ah", "ho ho ho")
- others that you consider useless for the purpose
Place the found words to [D:\git\LanguageApp\Resources.v3\filtered_out.txt] in categories
Copy all the others to [D:\git\LanguageApp\Resources.v3\3.german_freq_dict.Filtered.csv]

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes
