using System;
using System.Windows.Forms;

namespace TransGest.Interface
{
    /// <summary>Boîtes de dialogue communes aux formulaires.</summary>
    public static class AideAffichageMessages
    {
        public static void Info(string message)
        {
            MessageBox.Show(message, "TransGest", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Avertissement(string message)
        {
            MessageBox.Show(message, "TransGest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Erreur(Exception ex)
        {
            // InvalidOperationException = règle métier (message prévu pour l'utilisateur) ; le reste = erreur technique.
            string message = ex is InvalidOperationException || ex is ArgumentException
                ? ex.Message
                : "Une erreur est survenue : " + ex.Message;
            MessageBox.Show(message, "TransGest", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmer(string question)
        {
            return MessageBox.Show(question, "TransGest", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
