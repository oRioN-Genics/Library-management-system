using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace SarasaviLibrary.Forms
{
    // Puts the background pictures on the forms.
    // The two pictures are kept inside the .exe so nothing has to be copied.
    public static class FormBackground
    {
        // The pictures are read once and then kept here, so opening a window
        // again does not read them from the .exe all over again.
        private static Image loginPicture;
        private static Image formPicture;

        // The login window uses this one.
        public static Image Login
        {
            get
            {
                if (loginPicture == null)
                {
                    loginPicture = Load("bg-login.jpg");
                }
                return loginPicture;
            }
        }

        // The menu and all the process windows use this one.
        public static Image Form
        {
            get
            {
                if (formPicture == null)
                {
                    formPicture = Load("bg-form.jpg");
                }
                return formPicture;
            }
        }

        // Puts the picture behind the form and makes the labels see through,
        // otherwise every label paints a grey box on top of the picture.
        public static void Apply(Form form, Image background)
        {
            form.BackgroundImage = background;
            MakeTransparent(form);
        }

        private static void MakeTransparent(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is Label || child is RadioButton || child is CheckBox || child is GroupBox)
                {
                    child.BackColor = Color.Transparent;
                }
                if (child.Controls.Count > 0)
                {
                    MakeTransparent(child);
                }
            }
        }

        private static Image Load(string fileName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            string name = "SarasaviLibrary.Resources." + fileName;

            Stream stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
            {
                // If the picture is missing the program must still work.
                return null;
            }

            // The stream is not closed here. An Image made from a stream needs
            // that stream to stay open for as long as the picture is used.
            return Image.FromStream(stream);
        }
    }
}
