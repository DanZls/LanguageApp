# 1. Process frequency list: default form, junk words removal
Source: [LanguageApp\Resources.v3\german_freq_dict_50k.txt]
Results: [LanguageApp\Resources.v3\german_freq_dict_processed.csv]
FilteredOut: [Resources.GermanFrequencyList\1.List.FilteredOut.txt]
Language: [German]

Help to prepare a dictionary for Language learning app
For each line in the Source file, put the word in the default non-conjugated form
Write it to the Results file with its frequency
Do it for every word, even if duplicates start to appear
However, skip words:
- random words without sense
- words from other languages slipped into the list and not widely used in the target language
Put the filtered out words into the FilteredOut file sorted by categories

Work in small batches of 500 lines with subagents
After processing each batch, run another subagent to review the results for mistakes



# 2. Aggregate duplicate words
Source: [LanguageApp\Resources.v3\german_freq_dict_processed.csv]
Results: [LanguageApp\Resources.v3\3.german_freq_dict.Aggregated.csv]

Aggregate duplicate words with an automatic script
Each word must appear once with the frequency as the sum of frequencies across its duplicates
Sort the aggregated words in descending frequency order
Save results to the Results file



# 3. Filter out useless for learning words
Source: [Resources.GermanFrequencyList\2.Dictionary.Aggregated.csv]
Results: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
FilteredOut: [Resources.GermanFrequencyList\3.List.FilteredOut.txt]

Search the Source dictionary for words not useful in a language learning app:
- random words and abbreviations without sense
- meaningless words, especially interjections such as "ah", "oh" etc.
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

Work in small batches of 200 lines with subagents
After processing each batch, run another subagent to review the results for mistakes
Let them work in temporary files, review the results yourself after



# 4. Generate translations
Source: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
Results: [Resources.GermanFrequencyList\4.Files.GermanRussianGoogleTranslations]
Script: [Scripts\get_google_api_translation.py]

Generate [German-Russian] translations automatically using the Script
Put them in .txt files, in batches, 500 translations per file
Use 1.5 sec delay between api calls
Stop the process if api starts returning errors like 409
For each batch, create a file first, then start calling api and write to the end of the file after each call to maintain continuous progress



# 5. Process translations
Source: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
AutomaticTranslations: [Resources.GermanFrequencyList\4.Files.GermanRussianGoogleTranslations]
Results: [Resources.GermanFrequencyList\5.Dictionary.GermanRussianTranslations.csv]
SourceLanguage: [German]
TargetLanguage: [Russian]

Process all the rows in Source and add translations to TargetLanguage for each one
Choose the translations from AutomaticTranslations
However, do not copy the translations blindly, instead follow these instructions:
1. Add to the Results file named columns `Term`, `Translation`, `TranslationAlternatives`
    - in Translation put only one translation, the most relevant to learn and the most widely used in everyday life
    - in TranslationAlternatives (a json-like list) put 1-2 other translations (if also relevant enough)
    - both Term and Translation must be for a single meaning and consist of a single word (phrase) without synonyms provided along
    - if a provided translation is irrelevant, add a translation from your own knowledge
    - find a translation for each Source row, and do not skip any
    - if there is no good translation (i.e. articles to Russian), add "-" as translation
    - duplicates among translations of different terms are acceptable, focus on accurate translations instead of avoiding duplicates 
    - try to keep parts of speech consistent across term and translation (i.e. better translate "müssen" to "быть должным", not to "нужно")
    - verbs: if a verb translates to both perfective and imperfective, assume imperfective as default
    - nouns: add a proper article before a Term
2. Add to the Results file named columns `TermExample`, `TranslationExample`
    - example sentences
    - pick examples such that Term appears in TermExample, Translation appears in TranslationExample, and TermExample translates to TranslationExample
    - choose simple, structured, emotionally neutral examples that allow to see how words are used with their prepositions and declension
    - good examples: "Sie hat sich von ihm getrennt.", "Die Shuhe passen zu deinem Kleid."

Work in batches of 500 rows with subagents, launch all of them in parallel
Provide subagents with thoughtful prompts to increase accuracy
After every 500 rows, run a separate subagent without access to AutomaticTranslations to review your work independently



# 5. Create translations dictionary
Source: [Resources.GermanFrequencyList\3.Dictionary.Filtered.csv]
AutomaticTranslations: [Resources.GermanFrequencyList\4.Files.GermanRussianGoogleTranslations]
Results: [Resources.GermanFrequencyList\5.Dictionary.RussianGerman.csv]
Language1: [Russian]
Language2: [German]

Create a (Language1-Language2) dictionary with the following named columns:
1. "TranslationId"
 - simple index (1, 2, 3, ...)
2. "Term"
 - a term in Language1
3. "Translation"
 - a translation to Language2
4. "TranslationWordForms"
 - the value is a list, even if empty or with only one element
 - for nouns, add its plural form, if it is widely used (i.e. "die Bahnen")
 - for irregular verbs, add their Past and Perfect forms
5. "TermExample"
 - an example sentence in Language1
6. "TranslationExample"
 - an example sentence in Language2

For each term in the Source file, pick a translation from AutomaticTranslations files
However, do not copy the translations blindly, instead follow these instructions:
- choose only one Term, the most widely used in everyday life
- both Term and Translation must be for a single meaning and consist of a single word (phrase) without synonyms provided along
- if a provided translation is irrelevant, add a translation from your own knowledge
- add the proper article before a Translation
- pick examples such that Term appears in TermExample, Translation appears in TranslationExample, and TermExample translates to TranslationExample
- choose simple, structured, emotionally neutral examples that allow to see how words are used with their prepositions and declension
- good examples: "Sie hat sich von ihm getrennt.", "Die Shuhe passen zu deinem Kleid."
- find a translation for each Source row, and do not skip any
- if there is no translation, add "-" as translation and leave examples blank
- if a verb translates to both perfective and imperfective, assume imperfective as default
- try to keep parts of speech consistent across Term and Translation (i.e. better translate "müssen" to "быть должным", not to "нужно")

In this case, this is a reverse dictionary, so Term is [Russian] and Translation is [German]

Work in small batches of 200 lines with subagents
After processing each batch, run another subagent without access to AutomaticTranslations to review the results for mistakes



# 5. Add examples, word forms, articles
Copy the words to [D:\git\LanguageApp\Resources.v3\4.german_freq_dict.Examples.WordForms.Articles.csv]
Add additional columns:
1. "WordForms" (list, can be empty)
 - the value is a list, even if with only one element
 - for nouns, add its plural form, if it is widely used (i.e. "die Bahnen")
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