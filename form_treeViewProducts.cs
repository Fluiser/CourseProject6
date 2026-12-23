using CourseProject6.warehouseDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject6
{
    public partial class form_treeViewProducts : Form
    {
        List<warehouseDataSet.ProductRow> products;
        List<warehouseDataSet.Product_componentsRow> pcomponents;
        Dictionary<int, string> material_dict = new Dictionary<int, string>();
        Dictionary<int, string> quant_type = new Dictionary<int, string>();
        Dictionary<int, string> type_printout = new Dictionary<int, string>();
        public form_treeViewProducts()
        {
            InitializeComponent();
            MATERIAL_TYPETableAdapter mad = new MATERIAL_TYPETableAdapter();
            foreach(var m in mad.GetData().ToList())
                material_dict.Add(m._id, m.name_type);
            QUANTITY_TYPETableAdapter qad = new QUANTITY_TYPETableAdapter();
            foreach (var q in qad.GetData().ToList())
                quant_type.Add(q._id, q.name_type);
            TYPE_PRINTOUT_GLOSSARYTableAdapter tpad = new TYPE_PRINTOUT_GLOSSARYTableAdapter();
            foreach (var t in tpad.GetData().ToList())
                type_printout.Add(t._bitcode, t.name_type);


            rerender();
        }

        private void productBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
        }

        void rerender()
        {
            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();
            

            products = productTableAdapter.GetData().ToList();
            pcomponents = product_componentsTableAdapter.GetData().ToList();

            foreach (var product in products)
            {
                TreeNode pNode = new TreeNode($"Изделие #{product._id} ({(product.IswidthNull() ? 0 : product.width)}x{(product.IsheightNull() ? 0 : product.height)})");
                pNode.Tag = ((1 << 31) | product._id);
                foreach(var component in pcomponents.Where(c => c.PRODUCT_ID == product._id))
                {
                    string typepr = "";
                    foreach(var t in type_printout)
                    {
                        if ((t.Key & component.type_printout) != 0) {
                            if (typepr.Count() > 0)
                                typepr += ", ";
                            typepr += t.Value;
                        }
                    }
                    
                    TreeNode node = new TreeNode($"{material_dict[component.MATERIAL_TYPE_ID]} {component.quantity}{quant_type[component.QUANTITY_TYPE_ID]} {component.frames}мм, {component.imporst}мм, {component.arch_exntesion}мм, {typepr}");
                    node.Tag = component._id;
                    pNode.Nodes.Add(node);
                }
                treeView1.Nodes.Add(pNode);
            }

            treeView1.EndUpdate();
        }

        private void form_treeViewProducts_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Product". При необходимости она может быть перемещена или удалена.
            this.productTableAdapter.Fill(this.warehouseDataSet.Product);

        }

        private void treeView1_DoubleClick(object sender, EventArgs e)
        {
            TreeNode node = treeView1.SelectedNode;
            if (node == null) return;

            int id = (int)node.Tag;

            if((id & (1 << 31)) != 0)
            {
                id &= ~(1 << 31);

                var f = new form_editProduct();
                f.ShowDialog(id);
            } else
            {
                var f = new form_editComponents_product();
                f.ShowDialog(id);
            }
        }
    }
}
