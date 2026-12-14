using NUnit.Framework;
using LomeLife.Economy;
using LomeLife.Security;

namespace LomeLife.Tests
{
    /// <summary>
    /// Tests EditMode des utilitaires clients purs (sans dependance moteur) :
    /// validation des saisies et formatage FCFA. Les tests metier critiques
    /// (paiements, transitions de requests) vivent cote backend (Backend/Tests).
    /// </summary>
    public class ClientValidationTests
    {
        [Test]
        public void FormatFCFA_UsesSpaceThousandsSeparator()
        {
            Assert.AreEqual("1 250 000 FCFA", MoneyManager.FormatFCFA(1250000));
            Assert.AreEqual("0 FCFA", MoneyManager.FormatFCFA(0));
        }

        [Test]
        public void IsValidPseudonym_AcceptsValidNames()
        {
            Assert.IsTrue(InputValidator.IsValidPseudonym("Koffi_01"));
            Assert.IsTrue(InputValidator.IsValidPseudonym("Afi-Esi"));
            Assert.IsTrue(InputValidator.IsValidPseudonym("Mawuli"));
        }

        [Test]
        public void IsValidPseudonym_RejectsInvalidNames()
        {
            Assert.IsFalse(InputValidator.IsValidPseudonym(null));
            Assert.IsFalse(InputValidator.IsValidPseudonym("ab"));                    // trop court
            Assert.IsFalse(InputValidator.IsValidPseudonym("cecpseudonymesttroplong")); // trop long
            Assert.IsFalse(InputValidator.IsValidPseudonym("Bad Name!"));             // caracteres interdits
            Assert.IsFalse(InputValidator.IsValidPseudonym(" Koffi"));                // espace initial
        }
    }
}
