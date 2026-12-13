# Add term definitions
Edit file [D:\git\LanguageApp\Resources\dictionary_russian_frequency.csv]
Add another column named [DefinitionRussian]
Process all the rows and add definitions for each one
Choose definitions from [early generated Google API translations]
However, do not copy the definitions blindly, instead follow these instructions:
- choose only one, the most widely used in everyday life meaning and take the definition for it, take into account word tags along with a word
- if a definition actually contains several meanings, change it to contain only the important one (i.e. "3. Место сосредоточения чего-н.; важный пункт чего-н." -> "Место сосредоточения чего-нибудь")
- make the definition concise and informative without extra words (i.e. "2. Ход, развитие какого-н. явления, последовательная смена состояний в развитии чего-н." -> "Ход, развитие какого-нибудь явления")
- write the shortenings in full (i.e. "чего-н." -> "чего-нибудь")
- if a definition is absent or irrelevant, search ["D:\git\LanguageApp\Resources\_input_files\DictExplRuOzhegov.txt"] for it, or add it from your own knowledge
- for critical cases when you do not know what to choose, create a .txt file with available choices for me to review 
After every 1000 rows, run a separate subagent to review your work


# Add term translations
Edit file [D:\git\LanguageApp\Resources\dictionary_russian_frequency.csv]
Add columns named [TermGerman] (string) and [AlternativeTermsGerman] (list of strings)
Process all the rows and add translations for each one
Choose translations from [early generated Google API translations]
However, do not copy the translations blindly, instead follow these instructions:
- choose only one, the most widely used in everyday life, take into account word tags and definition along with a word, write it to [TermGerman]
- if a word has synonyms provided in translations, choose up to 2 very close and widely used ones, and write them to [AlternativeTermsGerman]
- alternative translation terms must strictly refer to the same definition as the main term
- if these alternative translation terms are not so close or are rarely used, it is better to add only one or none at all, in this case less is more
- if a provided translation is irrelevant (usually it is alone), add a translation from your own knowledge
After every 1000 rows, run a separate subagent without access to [early generated Google API translations] to review your work independently




