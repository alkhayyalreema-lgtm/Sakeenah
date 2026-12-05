
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SakeenahWeb.Data.Migrations
{
    public partial class SeedInitialDuas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Dua (Emotion, ArabicText, Source)
                SELECT 'sad',
                'أَنِّي مَسَّنِيَ الضُّرُّ وَأَنْتَ أَرْحَمُ الرَّاحِمِينَ',
                'Surah Al-Anbiya, 21:83'
                WHERE NOT EXISTS
                (SELECT 1 FROM Dua WHERE LOWER(Emotion) = 'sad');
            ");

            migrationBuilder.Sql(@"
                INSERT INTO Dua (Emotion, ArabicText, Source)
                SELECT 'anxious',
                'لَا إِلَٰهَ إِلَّا أَنْتَ سُبْحَانَكَ إِنِّي كُنْتُ مِنَ الظَّالِمِينَ',
                'Surah Al-Anbiya, 21:87'
                WHERE NOT EXISTS
                (SELECT 1 FROM Dua WHERE LOWER(Emotion) = 'anxious');
            ");

            migrationBuilder.Sql(@"
                INSERT INTO Dua (Emotion, ArabicText, Source)
                SELECT 'grateful',
                'رَبِّ أَوْزِعْنِي أَنْ أَشْكُرَ نِعْمَتَكَ الَّتِي أَنْعَمْتَ عَلَيَّ',
                'Surah An-Naml, 27:19 (excerpt)'
                WHERE NOT EXISTS
                (SELECT 1 FROM Dua WHERE LOWER(Emotion) = 'grateful');
            ");

            migrationBuilder.Sql(@"
                INSERT INTO Dua (Emotion, ArabicText, Source)
                SELECT 'happy',
                'رَبَّنَا آتِنَا فِي الدُّنْيَا حَسَنَةً وَفِي الْآخِرَةِ حَسَنَةً وَقِنَا عَذَابَ النَّارِ',
                'Surah Al-Baqarah, 2:201'
                WHERE NOT EXISTS
                (SELECT 1 FROM Dua WHERE LOWER(Emotion) = 'happy');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Preserve existing dua records.
        }
    }
}
