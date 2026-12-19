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
Source: [Resources.GermanFrequencyList\2.Dictionary.Aggregated.csv]
Results: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
FilteredOut: [Resources.GermanFrequencyList\3.List.FilteredOut.txt]

Search the Source dictionary for words not useful in a language learning app:
- random words and abbreviations without sense
- specialized or rarely used loanwords from other languages
- rude (except ones that have widely used acceptable meaning)
- jargon, street speech, dialectic (except ones that have widely used acceptable meaning)
- personal names, trademark products
- geographic places (except places related to the target language country)
- fantasy, fictional terms
- words that are usually learned in targeted groups (i.e. monthes, numbers, weekdays)
- words that have no learning value for a wide language learner
Place the filtered out words to the FilteredOut list in categories with English translations
Copy all the accepted to the Results file

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes



# 5. Generate translations
Source: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
Results: [Resources.GermanFrequencyList\4.Files.GermanRussianGoogleTranslations]
Script: [Scripts\get_google_api_translation.py]

Generate [German-Russian] translations using the Script
Put them in .txt files, in batches, 1000 translations per file
Use 1.5 sec delay between api calls
Stop the process if api starts returning errors like 409
For each batch, create a file first, then start calling api and write after each call to maintain continuous progress



# 4. Add examples, word forms, articles
Copy the words to [D:\git\LanguageApp\Resources.v3\4.german_freq_dict.Examples.WordForms.Articles.csv]
Add additional columns:
1. "WordForms" (list, can be empty)
 - for nouns, add its plural form, if it is widely used (i.e. "die Bahnen")
 - for verbs, add their present perfect forms
2. "Example"
 - add an example sentence that allows to understand how words are used, their prepositions and declension
 - assume the most used in everyday language sence of a word
 - good examples: "sich trennen"->"Sie hat sich von ihm getrennt.", "passen"->"Die Shuhe passen zu deinem Kleid."

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes



# 5.1. Add translations
Copy the words to [D:\git\LanguageApp\Resources.v3\5.german_freq_dict.GermanRussian.csv]
Add tranlslations to target [Russian] language
Add additional columns:
1. "Translation" 
 - add the most relevant translation in target language taking into account the word and the example
 - the translation must be for a single meaning and consist of a single word (phrase) to maintain 1-to-1 order and be able to be used in reverse
3. "TranslationExample" - translate the example to the target language as well

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes



# 6. Add pronunciation audio
Record an audio with pronunciation for each [German] term
Use an automated script and [D:\git\LanguageApp\Scripts\get_azure_audio.py]
Save audio files to [D:\git\LanguageApp\Resources.v3\6.Pronunciations]
Name files like [index]#German#[term].mp3, use mp3 format