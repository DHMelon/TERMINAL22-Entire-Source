public class SECRET_BRANCH
{
    /*
     *
                returned = "--- ---\n" +
       "    AKA: \n" +
       "    AGE: \n" +
       "    GENDER: \n" +
       "    INFO: ";
     */
    
    public static string SECRET_PROCESS(string newText)
    {
        string returned = "NO_SECRET";
        switch (newText)
        { 
            //Real people
            case "lila ozerdem":
            case "lila":
                returned = "---Lila Ozerdem---\n" +
                           "    AKA: Melon\n" +
                           "    AGE: 19\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Lila (Melon) Ozerdem, the creator of the ABYSS systems and the designer of the units for " +
                           "BEYOND. Suspected to be working on %#(%*#%%( with &^&%&&. The scarlet river does not speak to her yet is aware.";
                break;
            case "neris":
            case "neris mit":
                returned = "---NERIS MIT---\n" +
                           "    AKA: Neru\n" +
                           "    AGE: 19\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Can be described as the definition of unpredictable. Sweet beyond words, dangerous beyond comprehension.";
                break;
                                    
            case "tuna mert":
            case "tuna":
                returned = "---TUNA MERT IYIARI---\n" +
                           "    AKA: Tony Pizza\n" +
                           "    AGE: 19\n" +
                           "    GENDER: MALE\n" +
                           "    INFO: Fun, with a little bit of sweet on the side. Skilled guitarist known for his ability to get along with anyone.";
                break;
                                    
            case "shengdong":
            case "shengdong ren":
                returned = "---SHENGDONG REN---\n" +
                           "    AKA: Sandwich Apologist\n" +
                           "    AGE: 19\n" +
                           "    GENDER: AGENDER\n" +
                           "    INFO: Do not ask about their controller of choice.";
                break;
            
            case "shrey":
            case "shrey dekate":
                returned = "---SHREY DEKATE---\n" +
                           "    AKA: Bad Sleeper\n" +
                           "    AGE: 19\n" +
                           "    GENDER: NB\n" +
                           "    INFO: Needs access to grass ASAP.";
                
                break;
            
            case "cara":
            case "cara conspystery":
                returned = "---CARA CONSPYSTERY---\n" +
                           "    AKA:\n" +
                           "    AGE: 20\n" +
                           "    GENDER: AGENDER\n" +
                           "    INFO: Needs access to grass ASAP.";
                break;
            
            case "shay":
            case "shay mariza":
                returned = "[INF_WARNING]: DO NOT HEAR HER OUT WHEN SHE SAYS 'HEAR ME OUT'.";
                break;
            
            case "alice":
            case "alice shelton":
                returned = "---ALICE SHELTON---\n" +
                           "    AKA: LinWiz\n" +
                           "    AGE: 19\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Desperately needs to change her eating habits.";
                break;
            
            case "umay":
            case "umay irez":
                returned = "---UMAY IREZ---\n" +
                           "    AKA: Free Work Expert\n" +
                           "    AGE: 19\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Best co-op scooter user I've seen.";
                break;
            
            
            
            // Scarlet References
            case "lexi":
                returned = "[INF_CACHE_ERROR]: ACCESS DENIED.";
                break;
            
            case "sandra":
            case "sandra winters":
                returned = "---SANDRA WINTERS---\n" +
                           "    AKA: Aria of Time\n" +
                           "    AGE: 17\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Student at Clearspring High school. Close confidant of Lexi Collins.";
                break;
            
            case "trisha":
                returned = "---TRISHA ?????---\n" +
                           "    AKA: The Masked Soul\n" +
                           "    AGE: 16\n" +
                           "    GENDER: FEMALE\n" +
                           "    INFO: Trouble student of Clearspring High school. Close confidant of Lexi Collins.";
                break;
            
            
            
            // Personal Diary
            case "emre ozerdem":
            case "ihsan emre ozerdem":
                returned = "[INF_GENERAL_ERROR]: This person never really existed. " +
                           "They just thought so. They were wrong.";
                break;
            
            case "ihsan ozerdem":
                returned = "---IHSAN OZERDEM---\n" +
                           "    AGE: 86\n" +
                           "    INFO: Killed by a curse he couldn't understand. It will come for me next, " +
                           "but I understand it.";
                break;
            
            case "sena":
            case "sena akcayli":
                returned = "[INF_GENERAL_ERROR]: Somethings were not meant to be. Too many lines crossed.";
                break;
            
            case "michelle":
                returned = "[INF_GENERAL_ERROR]: Contrary to others, somethings were meant to be." +
                           "If only someone else had a shred of respect.";
                break;
            
            case "melo":
                returned = "---MELO---\n" +
                           "    AGE: 3\n" +
                           "    INFO: Best cat to ever live. Sorry not sorry.";
                break;
            
            case "rosa brown":
                returned = "[INF_GENERAL_ERROR]: File too old to be viewed. Update required. " +
                           "Although I doubt there will ever be an update";
                break;
            
            case "anti vanguard taxi squad":
                returned = "[INF_GENERAL_ERROR]: ...";
                break;
            
            
            // POPULAR PEOPLE
            case "charles white":
            case "charles white jr":
                returned = "---CHARLES WHITE JR.---\n" +
                           "    AKA: Moist\n" +
                           "    AGE: 29\n" +
                           "    GENDER: MALE\n" +
                           "    INFO: Popular funny person, watched by Lila to a ridiculous degree.";
                break;
            
            case "jacksepticeye":
            case "sean":
            case "sean mcloughlin":
                returned = "---SEAN MCLOUGHLIN---\n" +
                           "    AKA: Jack, Spedicy\n" +
                           "    AGE: 33\n" +
                           "    GENDER: MALE\n" +
                           "    INFO: From 3rd grade till now, always been my comfort internet person. " +
                           "Not in a para-social way though I just like his content.";
                break;
            
            case "ludwig":
            case "ludwig ahgren":
                returned = "---LUDWIG AHGREN---\n" +
                           "    AKA: Not your friend.\n" +
                           "    AGE: 28\n" +
                           "    GENDER: MALE\n" +
                           "    INFO: Not my friend.";
                break;
            
            case "markiplier":
            case "mark fischbach":
                returned = "---MARK FISCHBACH---\n" +
                           "    AKA: Hot.\n" +
                           "    AGE: 34\n" +
                           "    GENDER: MALE\n" +
                           "    INFO: Really cool idk nothing else to say.";
                break;
        }

        return returned;
    }
}