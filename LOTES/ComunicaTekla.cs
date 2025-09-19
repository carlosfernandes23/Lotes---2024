using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using TSM = Tekla.Structures.Model;
using Tekla.Structures.Model;
using Tekla.Structures;
using System.Collections;
using System.Windows.Forms;
using TSD = Tekla.Structures.Drawing;
using System.Reflection;
using Tekla.Structures.Drawing;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
using System.Web.UI.WebControls.WebParts;

namespace TeklaArtigosOfeliz
{
    class ComunicaTekla
    {
        public static ArrayList ListadePecasdoConjSelec()
        {

            ArrayList segParts = new ArrayList();
            TSM.Model model = new TSM.Model();
            TSM.ModelObjectEnumerator modelEnumerator = new TSM.UI.ModelObjectSelector().GetSelectedObjects();


            while (modelEnumerator.MoveNext())
            {
                TSM.Assembly ass = modelEnumerator.Current as TSM.Assembly;
                if (ass != null)
                {
                    foreach (var item in ass.GetSecondaries())
                    {
                        segParts.Add(item);
                    }
                    foreach (TSM.Assembly item in ass.GetSubAssemblies())
                    {
                        foreach (var item1 in item.GetSecondaries())
                        {
                            segParts.Add(item1);
                        }
                    }
                    segParts.Add(ass.GetMainPart());
                }
            }
            return segParts;
        }

        public static ArrayList ListadeConjuntosSelec()
        {
            ArrayList CONJ = new ArrayList();
            TSM.Model model = new TSM.Model();
            TSM.ModelObjectEnumerator modelEnumerator = new TSM.UI.ModelObjectSelector().GetSelectedObjects();


            while (modelEnumerator.MoveNext())
            {
                TSM.Assembly ass = modelEnumerator.Current as TSM.Assembly;
                if (ass != null)
                {
                    CONJ.Add(ass);
                }
            }
            return CONJ;
        }
    }
}