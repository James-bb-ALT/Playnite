using NUnit.Framework;
using Playnite;
using Playnite.Common;
using Playnite.Database;
using Playnite.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Playnite.Tests
{
    [TestFixture]
    public class CustomImageStringToImageConverterTests
    {
        [Test]
        public void LocalFileTest()
        {
            var image = Path.Combine(PlaynitePaths.ProgramPath, "Resources", "Images", "applogo.png");
            var result = ImageSourceManager.GetImage(image, false);
            Assert.AreEqual(typeof(BitmapImage), result.GetType());
        }

        [Test]
        public void ResourceTest()
        {
            var image = ImageSourceManager.GetImage("resources:/icon_dark.png", false);
            Assert.IsNotNull(image);
            Assert.AreNotEqual(DependencyProperty.UnsetValue, image);
        }

        [Test]
        public void WebTest()
        {
            FileSystem.DeleteDirectory(PlaynitePaths.ImagesCachePath);
            var image = @"http://playnite.link/applogo.png";
            var result = ImageSourceManager.GetImage(image, false);
            Assert.AreEqual(typeof(BitmapImage), result.GetType());
        }

        [Test]
        public void DatabaseTest()
        {
            var file = Path.Combine(PlaynitePaths.ProgramPath, "Resources", "Images", "applogo.png");
            using (var temp = TempDirectory.Create())
            using (var db = new GameDatabase(temp.TempPath))
            {
                db.OpenDatabase();
                var image = db.AddFile(file, Guid.NewGuid(), true, CancellationToken.None);
                ImageSourceManager.SetDatabase(db);
                var result = ImageSourceManager.GetImage(image, false);
                Assert.AreEqual(typeof(BitmapImage), result.GetType());
            }
        }

        [Test]
        public void MissingLocalImageNegativeCacheTest()
        {
            var sourceFile = Path.Combine(PlaynitePaths.ProgramPath, "Resources", "Images", "applogo.png");
            using (var temp = TempDirectory.Create())
            {
                var missingPath = Path.Combine(temp.TempPath, "missing_logo.png");
                Assert.IsNull(ImageSourceManager.GetImage(missingPath, true));
                Assert.IsNull(ImageSourceManager.GetImage(missingPath, true));

                File.Copy(sourceFile, missingPath);
                // While negatively cached, cached lookup returns null until invalidated
                Assert.IsNull(ImageSourceManager.GetImage(missingPath, true));

                // Uncached lookup bypasses the negative cache and clears the entry
                var loaded = ImageSourceManager.GetImage(missingPath, false);
                Assert.AreEqual(typeof(BitmapImage), loaded.GetType());

                // Subsequent cached lookup now succeeds
                var cachedLoaded = ImageSourceManager.GetImage(missingPath, true);
                Assert.AreEqual(typeof(BitmapImage), cachedLoaded.GetType());
            }
        }
    }
}
