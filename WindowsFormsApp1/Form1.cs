using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.IO;
using System.Xml.Serialization;
using System.Drawing.Imaging;
using System.Linq;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Panel drawingPanel;
        private Panel logicPanel;
        private TextBox txtLogicTitle;
        private PropertyGrid propertyGrid;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Button btnFullRecovery;
        private ToolStripButton btnCreateLogic;
        private ToolStrip leftToolStrip;
        private MenuStrip mainMenuStrip;
        
        private SplitContainer rightSplitContainer;
        private ListBox ioListBox;
        private bool isResizingRightPanel;
        private IOItem lastSelectedIOItem = null;
        private int rightPanelResizeStartX;
        private int rightPanelResizeStartWidth;
        public enum IOType
        {
            None,
            DO,
            DI,
            AO,
            AI,
            AD,
            BD,
            SB,
            SW
        }

        public class IOItem
        {
            public string Name { get; set; }
            public string PointName { get; set; }
            public IOType Type { get; set; }
            public int Memory { get; set; }
            public int Point { get; set; }

            public override string ToString()
            {
                const int NameColumnWidth = 25;
                string formattedName = Name;

                if (formattedName.Length > NameColumnWidth)
                {
                    formattedName = formattedName.Substring(0, NameColumnWidth - 3) + "...";
                }
                formattedName = formattedName.PadRight(NameColumnWidth);

                return string.Format("{0} | {1,-3} | Mod:{2,2} | P:{3,4}", formattedName, Type, Memory, Point);
            }
        }

        private static List<IOItem> ioItems = new List<IOItem>();
        private string[] logicPageTitles = new string[MAX_PAGES];
        private List<ImageInfo>[] logicPages = new List<ImageInfo>[MAX_PAGES];

        private void LoadIOCsv(string path = null)
        {
            if (ioItems == null)
                ioItems = new List<IOItem>();

            if (string.IsNullOrEmpty(path))
                path = @"c:\Users\LEEJH\OneDrive\Desktop\io.CSV";

            if (!File.Exists(path)) return;

            try
            {
                string[] lines = File.ReadAllLines(path);
                ioItems.Clear();
                if (lines.Length == 0) return;

                string[] headers = lines[0].Split(',').Select(x => x.Trim().Trim('"')).ToArray();
                int descIndex = Array.FindIndex(headers, x => x.Equals("DESCRIPTION", StringComparison.OrdinalIgnoreCase));
                int ptNameIndex = Array.FindIndex(headers, x => x.Equals("PT_NAME", StringComparison.OrdinalIgnoreCase));

                if (descIndex >= 0 && ptNameIndex >= 0)
                {
                    int typeIndex = Array.FindIndex(headers, x => x.Equals("PT_TYPE", StringComparison.OrdinalIgnoreCase));

                    foreach (string line in lines.Skip(1))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        string[] parts = line.Split(',');
                        if (parts.Length <= Math.Max(descIndex, ptNameIndex)) continue;

                        string name = parts[descIndex].Trim().Trim('"');
                        if (string.IsNullOrWhiteSpace(name)) continue;

                        string pointName = parts[ptNameIndex].Trim().Trim('"');
                        if (ioItems.Any(it => it.Name == name && it.PointName == pointName)) continue;

                        string typeStr = "";
                        int mem = 0;
                        int pnt = 0;

                        string[] pointNameParts = pointName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (pointNameParts.Length >= 2)
                        {
                            typeStr = pointNameParts[0];
                            string[] addressParts = pointNameParts[1].Split('-');
                            if (addressParts.Length >= 2)
                            {
                                int.TryParse(addressParts[0], out mem);
                                int.TryParse(addressParts[1], out pnt);
                            }
                        }

                        if (string.IsNullOrWhiteSpace(typeStr) && typeIndex >= 0 && parts.Length > typeIndex)
                        {
                            typeStr = parts[typeIndex].Trim().Trim('"');
                        }

                        IOType type = IOType.None;
                        if (typeStr.Equals("DI", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nDI", StringComparison.OrdinalIgnoreCase)) type = IOType.DI;
                        else if (typeStr.Equals("DO", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nDO", StringComparison.OrdinalIgnoreCase)) type = IOType.DO;
                        else if (typeStr.Equals("AI", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nAI", StringComparison.OrdinalIgnoreCase)) type = IOType.AI;
                        else if (typeStr.Equals("AO", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nAO", StringComparison.OrdinalIgnoreCase)) type = IOType.AO;
                        else if (typeStr.Equals("AD", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nAD", StringComparison.OrdinalIgnoreCase)) type = IOType.AD;
                        else if (typeStr.Equals("BD", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nBD", StringComparison.OrdinalIgnoreCase)) type = IOType.BD;
                        else if (typeStr.Equals("SB", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nSB", StringComparison.OrdinalIgnoreCase)) type = IOType.SB;
                        else if (typeStr.Equals("SW", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("nSW", StringComparison.OrdinalIgnoreCase)) type = IOType.SW;

                        ioItems.Add(new IOItem { Name = name, PointName = pointName, Type = type, Memory = mem, Point = pnt });
                    }

                    return;
                }

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',');
                    if (parts.Length >= 4)
                    {
                        string name = parts[0].Trim();
                        if (ioItems.Any(it => it.Name == name)) continue;

                        string typeStr = parts[1].Replace("\"", "").Trim();
                        int mem = 0;
                        int.TryParse(parts[2].Trim(), out mem);
                        int pnt = 0;
                        int.TryParse(parts[3].Replace("\"", "").Trim(), out pnt);

                        IOType type = IOType.None;
                        if (typeStr.Equals("nDI", StringComparison.OrdinalIgnoreCase)) type = IOType.DI;
                        else if (typeStr.Equals("nDO", StringComparison.OrdinalIgnoreCase)) type = IOType.DO;
                        else if (typeStr.Equals("nAI", StringComparison.OrdinalIgnoreCase)) type = IOType.AI;
                        else if (typeStr.Equals("nAO", StringComparison.OrdinalIgnoreCase)) type = IOType.AO;
                        else if (typeStr.Equals("nAD", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("AD", StringComparison.OrdinalIgnoreCase)) type = IOType.AD;
                        else if (typeStr.Equals("nBD", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("BD", StringComparison.OrdinalIgnoreCase)) type = IOType.BD;
                        else if (typeStr.Equals("nSB", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("SB", StringComparison.OrdinalIgnoreCase)) type = IOType.SB;
                        else if (typeStr.Equals("nSW", StringComparison.OrdinalIgnoreCase) || typeStr.Equals("SW", StringComparison.OrdinalIgnoreCase)) type = IOType.SW;

                        ioItems.Add(new IOItem { Name = name, Type = type, Memory = mem, Point = pnt });
                    }
                }
            }
            catch { }
        }

        public class ImageInfo
        {
            private Image _originalImage;
            public Point Location { get; set; }
            public IOType IOType { get; set; } = IOType.None;
            public string Name { get; set; } = "New Image";
            public string ButtonName { get; set; } = "";
            public int Memory { get; set; } = 0;
            public int Point { get; set; } = 0;
            public bool ShowName { get; set; } = true;
            public bool IsLogicBlock { get; set; } = false;
            public string FunctionName { get; set; } = null;
            public string[] Parameters { get; set; } = new string[0];
            private int _startImage = 0;
            private int _stopImage = 0;
            private int _imageCount = 0;

            public int StartImage
            {
                get => _startImage;
                set
                {
                    _startImage = value;
                    UpdateImageCountFromRange();
                }
            }

            public int StopImage
            {
                get => _stopImage;
                set
                {
                    _stopImage = value;
                    UpdateImageCountFromRange();
                }
            }

            public int ImageCount
            {
                get
                {
                    if (_startImage > 0 && _stopImage > 0)
                        return Math.Abs(_stopImage - _startImage) + 1;

                    return _imageCount;
                }
                set => _imageCount = value;
            }

            private void UpdateImageCountFromRange()
            {
                if (_startImage > 0 && _stopImage > 0)
                    _imageCount = Math.Abs(_stopImage - _startImage) + 1;
                else
                    _imageCount = 0;
            }

            public bool IsResizableShape { get; set; } = false;
            public Color ShapeColor { get; set; } = Color.Blue;
            private int _currentWidth;
            private int _currentHeight;

            public Image Image => _originalImage;

            public ImageInfo(Image image, Point location)
            {
                _originalImage = new Bitmap(image); 
                Location = location;
                _currentWidth = image.Width;
                _currentHeight = image.Height;
            }

            public ImageInfo(Point location, int width, int height, Color color)
            {
                _originalImage = null;
                Location = location;
                ShapeColor = color;
                _currentWidth = width;
                _currentHeight = height;
            }

            public int Width => _currentWidth;
            public int Height => _currentHeight;

            public void SetShapeSize(int width, int height) { _currentWidth = width; _currentHeight = height; }

            public void Dispose() { _originalImage?.Dispose(); }
        }
        private Image currentImageToPlace = null;
        private string nextImageName = "";

        private const int MAX_PAGES = 12;
        private List<ImageInfo>[] pages = new List<ImageInfo>[MAX_PAGES];
        private int currentScreenPageIndex = 1;
        private int currentLogicPageIndex = 0;
        private int ctColorButtonCount = 0;
        private bool isScreenEditorMode = true;
        private List<ImageInfo> CurrentPageImages => pages[currentScreenPageIndex];

        private static bool UsesIoParameterAtIndex5(string functionName)
        {
            return functionName == "CtAniLamp" ||
                   functionName == "CtColorLamp" ||
                   functionName == "CtColorButton" ||
                   functionName == "CtImgButton" ||
                   functionName == "CtScrButton" ||
                   functionName == "SetBottom";
        }

        private Panel navigationPanel;
        private Label lblPageInfo;
        private Button btnPrevPage;
        private Button btnNextPage;

        private ImageInfo selectedImageInfo = null;
        private List<ImageInfo> selectedImages = new List<ImageInfo>();
        private Rectangle selectionRect;
        private bool isSelecting;
        private int selectedParamIndex = -1;
        private Point dragOffset;

        private ContextMenuStrip imageContextMenu;
        private ToolStripMenuItem bringToFrontMenuItem;
        private ToolStripMenuItem sendToBackMenuItem;
        private ToolStripMenuItem assignIOMenuItem;
        private ToolStripMenuItem deleteMenuItem;
        private ToolStripMenuItem alignLeftRightMenuItem;
        private ToolStripMenuItem alignTopBottomMenuItem;
        private ToolStripMenuItem toggleNameMenuItem;

        public class ImagePropertySorter : ExpandableObjectConverter
        {
            public override bool GetPropertiesSupported(ITypeDescriptorContext context) => true;
            public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
            {
                PropertyDescriptorCollection pdc = base.GetProperties(context, value, attributes);
                List<PropertyDescriptor> properties = new List<PropertyDescriptor>();

                ImageProperties imageProps = value as ImageProperties;
                bool isResizable = imageProps?.IsResizableShape ?? false;
                bool isLogic = imageProps?.IsLogicBlock ?? false;
                string funcName = imageProps?.FunctionName;

                foreach (PropertyDescriptor prop in pdc)
                {
                    if (prop.Name == "Name" && isLogic && !string.IsNullOrEmpty(funcName))
                    {
                        properties.Add(TypeDescriptor.CreateProperty(typeof(ImageProperties), prop, new ReadOnlyAttribute(true)));
                    }
                    else if (prop.Name == nameof(ImageProperties.X) || prop.Name == nameof(ImageProperties.Y))
                    {
                        properties.Add(TypeDescriptor.CreateProperty(typeof(ImageProperties), prop, new ReadOnlyAttribute(isLogic)));
                    }
                    else if (prop.Name == nameof(ImageProperties.Width) || prop.Name == nameof(ImageProperties.Height))
                    {
                        properties.Add(TypeDescriptor.CreateProperty(typeof(ImageProperties), prop, new ReadOnlyAttribute(!isResizable)));
                    }
                    else if (prop.Name == nameof(ImageProperties.ShapeColor))
                    {
                        properties.Add(TypeDescriptor.CreateProperty(typeof(ImageProperties), prop, new BrowsableAttribute(isResizable)));
                    }
                    else
                    {
                        properties.Add(prop);
                    }
                }
                return new PropertyDescriptorCollection(properties.ToArray()).Sort();
            }
        }

        public class FunctionTypeConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context) => true;
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) => true;
            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                return new StandardValuesCollection(new string[] { "열기", "닫기", "저장하기", "취소", "Set열기" });
            }
        }

        public class IONameConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context) => true;
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) => false;
            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                return new StandardValuesCollection(ioItems.Select(x => x.Name).ToList());
            }
        }

        public class ButtonNameConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context) => true;
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) => true;
            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                return new StandardValuesCollection(new string[] { "열기", "닫기", "저장하기", "취소", "Set열기" });
            }
        }

        [TypeConverter(typeof(ImagePropertySorter))]
        public class ImageProperties
        {
            private ImageInfo _imageInfo;
            private Action _repaintAction;
            private Action _refreshGridAction;

            public ImageProperties(ImageInfo imageInfo, Action repaintAction, Action refreshGridAction = null)
            {
                _imageInfo = imageInfo;
                _repaintAction = repaintAction;
                _refreshGridAction = refreshGridAction;
            }

            [Browsable(false)]
            public bool IsResizableShape => _imageInfo.IsResizableShape;

            [Browsable(false)]
            public bool IsLogicBlock => _imageInfo.IsLogicBlock;

            [Browsable(false)]
            public bool IsOnLogicPage1 { get; set; } = false;

            [Browsable(false)]
            public string FunctionName => _imageInfo.FunctionName;

            private void UpdateImageCountFromRange()
            {
                if (_imageInfo.StartImage > 0 && _imageInfo.StopImage > 0)
                    _imageInfo.ImageCount = Math.Abs(_imageInfo.StopImage - _imageInfo.StartImage) + 1;
                else
                    _imageInfo.ImageCount = 0;
            }

            [Category("Logic")]
            [DisplayName("버튼 이름")]
            [Description("개체에 연결된 함수를 설정합니다.")]
            [ReadOnly(true)]
            [TypeConverter(typeof(FunctionTypeConverter))]
            public string Function
            {
                get => _imageInfo.FunctionName ?? "SetBottom";
                set
                {
                    if (_imageInfo.FunctionName != value)
                    {
                        _imageInfo.FunctionName = value;
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Image")]
            [DisplayName("Start Img")]
            [Description("시작 이미지 번호를 설정합니다.")]
            [RefreshProperties(RefreshProperties.All)]
            public int StartImage
            {
                get => _imageInfo.StartImage;
                set
                {
                    _imageInfo.StartImage = value;
                    UpdateImageCountFromRange();
                    _repaintAction?.Invoke();
                    _refreshGridAction?.Invoke();
                }
            }

            [Category("Image")]
            [DisplayName("Stop Img")]
            [Description("종료 이미지 번호를 설정합니다.")]
            [RefreshProperties(RefreshProperties.All)]
            public int StopImage
            {
                get => _imageInfo.StopImage;
                set
                {
                    _imageInfo.StopImage = value;
                    UpdateImageCountFromRange();
                    _repaintAction?.Invoke();
                    _refreshGridAction?.Invoke();
                }
            }

            [Category("Image")]
            [DisplayName("Image Cou")]
            [Description("이미지의 개수(프레임 수)를 설정합니다.")]
            public int ImageCount
            {
                get => _imageInfo.ImageCount;
                set { _imageInfo.ImageCount = value; _repaintAction?.Invoke(); }
            }


            [Category("Location")]
            [DisplayName("X Position")]
            [Description("The X coordinate of the image.")]
            public int X
            {
                get => _imageInfo.Location.X;
                set
                {
                    if (_imageInfo.Width != 800 && !_imageInfo.IsLogicBlock && _imageInfo.Location.X != value)
                    {
                        _imageInfo.Location = new Point(value, _imageInfo.Location.Y);
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Location")]
            [DisplayName("Y Position")]
            [Description("The Y coordinate of the image.")]
            public int Y
            {
                get => _imageInfo.Location.Y;
                set
                {
                    if (_imageInfo.Width != 800 && !_imageInfo.IsLogicBlock && _imageInfo.Location.Y != value)
                    {
                        _imageInfo.Location = new Point(_imageInfo.Location.X, value);
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Size")]
            [DisplayName("Width")]
            [Description("The width of the object.")]
            [ReadOnly(true)]
            public int Width
            {
                get => _imageInfo.Width;
                set
                {
                    if (_imageInfo.IsResizableShape && _imageInfo.Width != value)
                    {
                        _imageInfo.SetShapeSize(value, _imageInfo.Height);
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Size")]
            [DisplayName("Height")]
            [Description("The height of the object.")]
            [ReadOnly(true)]
            public int Height
            {
                get => _imageInfo.Height;
                set
                {
                    if (_imageInfo.IsResizableShape && _imageInfo.Height != value)
                    {
                        _imageInfo.SetShapeSize(_imageInfo.Width, value);
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Configuration")]
            [DisplayName("Button Type")]
            [Description("버튼의 타입(None, DO, DI, AO, AI)을 설정합니다.")]
            public IOType IOType
            {
                get => _imageInfo.IOType;
                set
                {
                    if (_imageInfo.IOType == value) return;
                    _imageInfo.IOType = value;
                    _repaintAction?.Invoke();
                }
            }

            [Category("Appearance")]
            [DisplayName("Shape Color")]
            [Description("The color of the shape.")]
            [Browsable(false)]
            public Color ShapeColor
            {
                get => _imageInfo.ShapeColor;
                set
                {
                    if (_imageInfo.IsResizableShape && _imageInfo.ShapeColor != value)
                    {
                        _imageInfo.ShapeColor = value;
                        _repaintAction?.Invoke();
                    }
                }
            }

            [Category("Appearance")]
            [DisplayName("이름 감추기")]
            [Description("화면에서 개체의 이름을 표시할 여부를 설정합니다.")]
            public bool ShowName
            {
                get => !_imageInfo.ShowName;
                set
                {
                    _imageInfo.ShowName = !value;
                    _repaintAction?.Invoke();
                }
            }

            [Category("Name")]
            [DisplayName("Name")]
            [Description("이미지 개체의 이름을 설정합니다.")]
            [TypeConverter(typeof(IONameConverter))]
            public string Name
            {
                get => _imageInfo.Name;
                set
                {
                    _imageInfo.Name = value;
                    if (UsesIoParameterAtIndex5(_imageInfo.FunctionName) &&
                        _imageInfo.Parameters != null &&
                        _imageInfo.Parameters.Length > 5)
                    {
                        _imageInfo.Parameters[5] = value;
                    }

                    var matched = ioItems.FirstOrDefault(i => i.Name == value);
                    if (matched != null)
                    {
                        _imageInfo.IOType = matched.Type;
                        _imageInfo.Memory = matched.Memory;
                        _imageInfo.Point = matched.Point;
                        _refreshGridAction?.Invoke();
                    }
                    _repaintAction?.Invoke();
                }
            }

            [Category("Configuration")]
            [DisplayName("버튼 이름")]
            [Description("버튼 이름을 설정합니다.")]
            [TypeConverter(typeof(ButtonNameConverter))]
            public string ButtonName
            {
                get => _imageInfo.ButtonName;
                set
                {
                    _imageInfo.ButtonName = value;
                    _repaintAction?.Invoke();
                }
            }

            [Category("Configuration")]
            [DisplayName("Module")]
            [Description("모듈(Module) 번호를 설정합니다.")]
            public int Memory
            {
                get => _imageInfo.Memory;
                set
                {
                    _imageInfo.Memory = value;
                    _repaintAction?.Invoke();
                }
            }

            [Category("Configuration")]
            [DisplayName("Point")]
            [Description("포인트 값을 설정합니다.")]
            public int Point
            {
                get => _imageInfo.Point;
                set
                {
                    _imageInfo.Point = value;
                    _repaintAction?.Invoke();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (isScreenEditorMode && selectedImages.Count > 0 && drawingPanel.Visible)
            {
                int step = (Control.ModifierKeys & Keys.Shift) == Keys.Shift ? 10 : 1;
                bool handled = false;
                int dx = 0, dy = 0;
                
                Keys key = keyData & Keys.KeyCode;
                if (key == Keys.Left) { dx = -step; handled = true; }
                else if (key == Keys.Right) { dx = step; handled = true; }
                else if (key == Keys.Up) { dy = -step; handled = true; }
                else if (key == Keys.Down) { dy = step; handled = true; }

                if (handled)
                {
                    foreach (var img in selectedImages)
                    {
                        Point loc = img.Location;
                        loc.X += dx; loc.Y += dy;
                        img.Location = loc;
                        SyncSelectedImageToLogic(img);
                    }
                    drawingPanel.Invalidate();
                    propertyGrid.Refresh();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public Form1()
        {
            for (int i = 0; i < MAX_PAGES; i++)
            {
                pages[i] = new List<ImageInfo>();
                logicPages[i] = new List<ImageInfo>();
                logicPageTitles[i] = $"로직 페이지  {i + 1}";
            }
            InitializeComponent();
            InitializeMainMenu();
            InitializeStatusBar();
            InitializeRightPanel(); 
            InitializePropertyGrid();
            InitializeLeftToolStrip();
            InitializeDrawingPanel();
            InitializeNavigation();
            InitializeLogicPanel(); 
            LoadIOCsv();
            this.BackColor = Color.DarkGray;
            this.FormClosing += Form1_FormClosing;
            CenterDrawingPanel();
        }

        private void InitializeMainMenu()
        {
            mainMenuStrip = new MenuStrip();

            ToolStripMenuItem screenEditorItem = new ToolStripMenuItem("모드 변환", null, (s, e) => SwitchMode(true));
            ToolStripMenuItem logicEditorItem = new ToolStripMenuItem("로직 편집(&L)", null, (s, e) => SwitchMode(false));

            mainMenuStrip.Items.Add(screenEditorItem);
            mainMenuStrip.Items.Add(logicEditorItem);

            this.MainMenuStrip = mainMenuStrip;
            this.Controls.Add(mainMenuStrip);
        }

        private void InitializeLogicPanel()
        {
            logicPanel = new Panel();
            logicPanel.BackColor = Color.FromArgb(45, 45, 48);
            logicPanel.Visible = false;
            logicPanel.BorderStyle = BorderStyle.FixedSingle;
            logicPanel.AutoScroll = true;

            Label lblTitle = new Label
            {
                Text = "이름 보이기",
                ForeColor = Color.White,
                Location = new Point(10, 5),
                AutoSize = true
            };

            txtLogicTitle = new TextBox
            {
                Location = new Point(120, 2),
                Width = 500,
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtLogicTitle.TextChanged += (s, e) => {
                if (logicPanel.Visible && txtLogicTitle.Focused) logicPageTitles[currentLogicPageIndex] = txtLogicTitle.Text;
            };

            logicPanel.MouseDown += (s, e) => {
                selectedImageInfo = null;
                selectedParamIndex = -1;
                propertyGrid.SelectedObject = null;
                
                Point logicalPoint = new Point(e.X - logicPanel.AutoScrollPosition.X, e.Y - logicPanel.AutoScrollPosition.Y);
                var list = logicPages[currentLogicPageIndex];
                for (int i = list.Count - 1; i >= 0; i--) {
                    var block = list[i];

                    if (currentLogicPageIndex < 2)
                    {
                        Rectangle xRect = new Rectangle(block.Location.X - 25, block.Location.Y, 20, block.Height);
                        if (xRect.Contains(logicalPoint))
                        {
                            list.RemoveAt(i);
                            var sortedList = list.OrderBy(b => b.Location.Y).ToList();
                            for (int k = 0; k < sortedList.Count; k++)
                            {
                                sortedList[k].Location = new Point(sortedList[k].Location.X, 40 + (k * 27));
                            }
                            logicPanel.Invalidate();
                            UpdateLogicScrollSize();
                            return;
                        }
                    }

                    if (new Rectangle(list[i].Location, new Size(list[i].Width, list[i].Height)).Contains(logicalPoint)) {
                        selectedImageInfo = list[i];
                        dragOffset = new Point(logicalPoint.X - list[i].Location.X, logicalPoint.Y - list[i].Location.Y);
                        
                        if (selectedImageInfo.IsLogicBlock && !string.IsNullOrEmpty(selectedImageInfo.FunctionName))
                        {
                            int localX = logicalPoint.X - selectedImageInfo.Location.X;
                            int curXOff = 125;
                            string fn = selectedImageInfo.FunctionName;
                            int maxP = 0;
                            if (fn == "PASS_SW") maxP = 4; else if (fn == "PASS_SB") maxP = 2; else if (fn == "CtScrButton" || fn == "CtFunButton" || fn == "CtColorButton" || fn == "SetBottom") maxP = 6;
                            else if (fn == "CtImgButton") maxP = 7;
                            else if (fn == "SetImage") maxP = 4;
                        else if (fn == "CtColorLamp" || fn == "CtAniLamp") maxP = 8;

                            for (int pIdx = 0; pIdx < maxP; pIdx++)
                            {
                                int w = (fn == "CtScrButton") ? (pIdx == 5 ? 250 : 60) : 
                                        (fn == "CtFunButton") ? (pIdx == 0 ? 100 : (pIdx == 5 ? 200 : 60)) : 
                                        (fn == "PASS_SW" || fn == "PASS_SB") ? 110 : 
                                        (fn == "CtColorLamp" || fn == "CtColorButton" || fn == "CtAniLamp" || fn == "CtImgButton") ? 80 : 
                                        (fn == "SetImage") ? 110 : 50;

                                if (pIdx >= 1 && pIdx <= 4 && fn.StartsWith("Ct")) w /= 2;

                                if (pIdx >= 5 && pIdx <= 7 && fn.StartsWith("Ct")) w = (int)(w * 1.4);

                                if (localX >= curXOff && localX <= curXOff + w) { selectedParamIndex = pIdx; break; }
                                curXOff += w + 5;
                            }
                        }

                        var props = new ImageProperties(selectedImageInfo, logicPanel.Invalidate, propertyGrid.Refresh);
                        props.IsOnLogicPage1 = (currentLogicPageIndex == 0);
                        propertyGrid.SelectedObject = props;
                        break;
                    }
                }
                logicPanel.Invalidate();
            };

            logicPanel.MouseDoubleClick += (s, e) => {
                Point logicalPoint = new Point(e.X - logicPanel.AutoScrollPosition.X, e.Y - logicPanel.AutoScrollPosition.Y);
                var list = logicPages[currentLogicPageIndex];
                var block = list.LastOrDefault(b => new Rectangle(b.Location, new Size(b.Width, b.Height)).Contains(logicalPoint));
                
                if (block != null) {
                    if (block.IsLogicBlock && !string.IsNullOrEmpty(block.FunctionName))
                    {
                        if (selectedParamIndex != -1)
                        {
                            if (currentLogicPageIndex == 0 && selectedParamIndex == 5)
                            {
                                MessageBox.Show("로직 1페이지에서는 핸들 이름은 화면 편집기에서 수정해야 합니다.", "알림");
                                return;
                            }

                            string oldVal = block.Parameters[selectedParamIndex];
                            string newVal = InputBoxForm.Show($"매개변수  {selectedParamIndex + 1} 수정:", "텍스트 편집", oldVal);
                            if (!string.IsNullOrEmpty(newVal)) block.Parameters[selectedParamIndex] = newVal;
                            logicPanel.Invalidate();
                        }
                        else
                        {
                            MessageBox.Show("수정할 칸(흰색 상자)을 먼저 클릭한 후 더블 클릭하세요.", "안내");
                        }
                    }
                    else
                    {
                        string newText = InputBoxForm.Show("블록 이름을 수정하세요:", "텍스트 편집", block.Name);
                        if (!string.IsNullOrEmpty(newText)) {
                            block.Name = newText;
                            logicPanel.Invalidate();
                            propertyGrid?.Refresh();
                        }
                    }
                }
            };

            logicPanel.MouseMove += (s, e) => {
            };

            logicPanel.Paint += (s, e) => {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.TranslateTransform(logicPanel.AutoScrollPosition.X, logicPanel.AutoScrollPosition.Y);
                
                foreach (var block in logicPages[currentLogicPageIndex]) {
                    if (currentLogicPageIndex < 2)
                    {
                        Rectangle xRect = new Rectangle(block.Location.X - 25, block.Location.Y, 20, block.Height);
                        using (Brush xBrush = new SolidBrush(Color.FromArgb(200, 80, 80)))
                            e.Graphics.FillRectangle(xBrush, xRect);
                        e.Graphics.DrawRectangle(Pens.DimGray, xRect);
                        e.Graphics.DrawString("X", new Font(this.Font, FontStyle.Bold), Brushes.White, xRect.X + 3, xRect.Y + 5);
                    }

                    if (block.IsLogicBlock && !string.IsNullOrEmpty(block.FunctionName))
                    {
                        Rectangle nameRect = new Rectangle(block.Location.X, block.Location.Y, 120, block.Height);
                        e.Graphics.FillRectangle(new SolidBrush(block.ShapeColor), nameRect);
                        e.Graphics.DrawRectangle(Pens.Black, nameRect);
                        e.Graphics.DrawString(block.FunctionName, new Font(this.Font, FontStyle.Bold), Brushes.White, nameRect.X + 5, nameRect.Y + 6);

                        int loopMaxParams = 0;
                        if (block.FunctionName == "PASS_SW") loopMaxParams = 4;
                        else if (block.FunctionName == "PASS_SB") loopMaxParams = 2;
                        else if (block.FunctionName == "CtScrButton" || block.FunctionName == "CtFunButton" || block.FunctionName == "CtColorButton" || block.FunctionName == "SetBottom") loopMaxParams = 6;
                        else if (block.FunctionName == "SetImage") loopMaxParams = 4;
                        else if (block.FunctionName == "CtImgButton") loopMaxParams = 7;
                        else if (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtAniLamp") loopMaxParams = 8;

                        int currentXOffset = 125;
                        for (int i = 0; i < loopMaxParams; i++)
                        {
                            int drawW = (block.FunctionName == "CtScrButton") ? (i == 5 ? 250 : 60) : 
                                        (block.FunctionName == "CtFunButton") ? (i == 0 ? 100 : (i == 5 ? 200 : 60)) : 
                                        (block.FunctionName == "PASS_SW" || block.FunctionName == "PASS_SB") ? 110 : 
                                        (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtColorButton" || block.FunctionName == "CtAniLamp" || block.FunctionName == "CtImgButton") ? 80 : 50; 
                            if (block.FunctionName == "SetImage") drawW = 110;

                            if (i >= 1 && i <= 4 && block.FunctionName.StartsWith("Ct")) drawW /= 2;

                            if (i >= 5 && i <= 7 && block.FunctionName.StartsWith("Ct")) drawW = (int)(drawW * 1.4);

                            Rectangle pRect = new Rectangle(block.Location.X + currentXOffset, block.Location.Y, drawW, block.Height);
                            
                            Brush boxBrush = (block.FunctionName == "CtFunButton" && i == 6) ? Brushes.Blue : Brushes.White;
                            e.Graphics.FillRectangle(boxBrush, pRect);
                            e.Graphics.DrawRectangle(Pens.DimGray, pRect);
                            
                            string pText = (i < block.Parameters.Length) ? block.Parameters[i] : "";
                            Brush textBrush = (block.FunctionName == "CtFunButton" && i == 6) ? Brushes.White : Brushes.Black;
                            e.Graphics.DrawString(pText, new Font(this.Font.FontFamily, 8), textBrush, pRect.X + 2, pRect.Y + 6);
                            currentXOffset += drawW + 5;
                        }
                    }
                    else
                    {
                        if (block.Image != null)
                        {
                            e.Graphics.DrawImage(block.Image, block.Location);
                        }
                        else
                        {
                            using (SolidBrush brush = new SolidBrush(block.ShapeColor))
                            {
                                e.Graphics.FillRectangle(brush, block.Location.X, block.Location.Y, block.Width, block.Height);
                            }
                            e.Graphics.DrawRectangle(Pens.DimGray, block.Location.X, block.Location.Y, block.Width - 1, block.Height - 1);
                        }

                        if (block.ShowName && !string.IsNullOrEmpty(block.Name)) {
                            e.Graphics.DrawString(block.Name, new Font(this.Font, FontStyle.Bold), Brushes.White, block.Location.X + 5, block.Location.Y + 8);
                        }
                    }
                }
                if (selectedImageInfo != null && logicPanel.Visible) {
                    using (Pen p = new Pen(Color.Yellow, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                    {
                        if (selectedParamIndex != -1)
                        {
                            int highlightXOffset = 125;
                            for (int k = 0; k < selectedParamIndex; k++)
                            {
                                int prevW = (selectedImageInfo.FunctionName == "CtScrButton") ? (k == 5 ? 250 : 60) : 
                                            (selectedImageInfo.FunctionName == "CtFunButton") ? (k == 0 ? 100 : (k == 5 ? 200 : 60)) : 
                                            (selectedImageInfo.FunctionName == "PASS_SW" || selectedImageInfo.FunctionName == "PASS_SB") ? 110 : 
                                            (selectedImageInfo.FunctionName == "CtColorLamp" || selectedImageInfo.FunctionName == "CtColorButton" || selectedImageInfo.FunctionName == "CtAniLamp" || selectedImageInfo.FunctionName == "CtImgButton" || selectedImageInfo.FunctionName == "SetBottom") ? 80 : 
                                            (selectedImageInfo.FunctionName == "SetImage") ? 110 : 50;

                                if (k >= 1 && k <= 4 && selectedImageInfo.FunctionName.StartsWith("Ct")) prevW /= 2;

                                if (k >= 5 && k <= 7 && selectedImageInfo.FunctionName.StartsWith("Ct")) prevW = (int)(prevW * 1.4);

                                highlightXOffset += prevW + 5;
                            }

                            int highlightW = (selectedImageInfo.FunctionName == "CtScrButton") ? (selectedParamIndex == 5 ? 250 : 60) :
                                             (selectedImageInfo.FunctionName == "CtFunButton") ? (selectedParamIndex == 0 ? 100 : (selectedParamIndex == 5 ? 200 : (selectedParamIndex == 6 ? 80 : 60))) :
                                             (selectedImageInfo.FunctionName == "PASS_SW" || selectedImageInfo.FunctionName == "PASS_SB") ? 110 : 
                                             (selectedImageInfo.FunctionName == "CtColorLamp" || selectedImageInfo.FunctionName == "CtColorButton" || selectedImageInfo.FunctionName == "CtAniLamp" || selectedImageInfo.FunctionName == "CtImgButton" || selectedImageInfo.FunctionName == "SetBottom") ? 80 : 50; 
                            if (selectedImageInfo.FunctionName == "SetImage") highlightW = 110;

                            if (selectedParamIndex >= 1 && selectedParamIndex <= 4 && selectedImageInfo.FunctionName.StartsWith("Ct")) highlightW /= 2;

                            if (selectedParamIndex >= 5 && selectedParamIndex <= 7 && selectedImageInfo.FunctionName.StartsWith("Ct")) highlightW = (int)(highlightW * 1.4);

                            Rectangle pRect = new Rectangle(selectedImageInfo.Location.X + highlightXOffset, selectedImageInfo.Location.Y, highlightW, selectedImageInfo.Height);
                            e.Graphics.DrawRectangle(p, pRect);
                        }
                        else
                        {
                            e.Graphics.DrawRectangle(p, new Rectangle(selectedImageInfo.Location, new Size(selectedImageInfo.Width, selectedImageInfo.Height)));
                        }
                    }
                }
            };

            PopulateDefaultLogic();

            UpdateLogicScrollSize();
            UpdatePageInfo();

            btnFullRecovery = new Button
            {
                Text = "전체 복구",
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(192, 0, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = false,
                Cursor = Cursors.Hand
            };
            btnFullRecovery.Click += (s, e) => {
                if (currentLogicPageIndex == 0) {
                    logicPages[0].Clear();
                    string[] recoveryList = { "#include \"UserPro.h\"", "#include \"PointSc.h\"", "#include \"Keypad.h\"", "extern HANDLE g_hTitle;", "extern struct tm* g_pCurrTime;", "HANDLE s_hTitle;", "HANDLE s_hTitle2;", "HANDLE s_hTitle3;", "HANDLE s_hTitle4;", "HANDLE s_hTitle5;", "HANDLE s_hTitle6;", "HANDLE s_hTitle7;", "HANDLE s_hTitle8;", "HANDLE s_hTitle9;", "HANDLE s_hTitle10;" };
                    for (int i = 0; i < recoveryList.Length; i++) {
                        logicPages[0].Add(new ImageInfo(new Point(60, 40 + (i * 27)), 220, 25, Color.FromArgb(0, 122, 204)) { Name = recoveryList[i], IsLogicBlock = true });
                    }
                }
                else if (currentLogicPageIndex == 1) {
                    logicPages[1].Clear();
                    var rp2 = logicPages[1];
                    for (int i = 0; i < 30; i++)
                    {
                        rp2.Add(new ImageInfo(new Point(60, 40 + (i * 27)), 700, 25, Color.FromArgb(43, 87, 151)) 
                        {
                            IsLogicBlock = true, FunctionName = "PASS_SW", Name = $"PASS_SW_{i+1}",
                            Parameters = new string[] { "nAD_Point", "nSW_Point", "0", "0" }
                        });
                    }
                    for (int i = 0; i < 30; i++)
                    {
                        rp2.Add(new ImageInfo(new Point(60, 40 + (30 * 27) + (i * 27)), 700, 25, Color.FromArgb(43, 87, 151)) 
                        {
                            IsLogicBlock = true, FunctionName = "PASS_SB", Name = $"PASS_SB_{i+1}",
                            Parameters = new string[] { "nBD_Point", "nSB_Point" }
                        });
                    }
                }
                else if (currentLogicPageIndex == 0) {
                    logicPages[0].RemoveAll(b => !string.IsNullOrEmpty(b.FunctionName));
                    var rp1 = logicPages[0];
                    string[] recBHandles = { "g_hTitle", "s_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10" };
                    for (int i = 0; i < recBHandles.Length; i++)
                    {
                        rp1.Add(new ImageInfo(new Point(60, 40 + ((15 + i) * 27)), 700, 25, Color.FromArgb(150, 0, 136))
                        { 
                            IsLogicBlock = true, FunctionName = "CtScrButton", Name = "하단 이동 버튼 생성",
                            Parameters = new string[] { "hTit", (55 + (i * 40)).ToString(), "400", "79", "29", recBHandles[i] }
                        });
                    }
                    string[] recFNames = { "RunAlarmMid", "RunScheduleWeek", "RunSetting" };
                    int[] recFXPos = { 480, 520, 559 };
                    for (int i = 0; i < recFNames.Length; i++)
                    {
                        rp1.Add(new ImageInfo(new Point(60, 40 + ((15 + recBHandles.Length + i) * 27)), 700, 25, Color.FromArgb(150, 0, 136))
                        {
                            IsLogicBlock = true, FunctionName = "CtFunButton", Name = "하단 기능 버튼 생성",
                            Parameters = new string[] { "hTit", recFXPos[i].ToString(), "400", "79", "29", recFNames[i] }
                        });
                    }
                }
                else if (currentLogicPageIndex == 3) {
                    logicPages[3].Clear();
                    var rp4 = logicPages[3];
                }
                logicPanel.Invalidate();
                UpdateLogicScrollSize();
            };
            if (!this.Controls.Contains(btnFullRecovery)) { this.Controls.Add(btnFullRecovery); btnFullRecovery.BringToFront(); }

            logicPanel.Controls.Add(lblTitle);
            logicPanel.Controls.Add(txtLogicTitle);
            if (!this.Controls.Contains(logicPanel)) { this.Controls.Add(logicPanel); }
        }

        private void UpdateLogicScrollSize()
        {
            if (logicPanel == null) return;
            var list = logicPages[currentLogicPageIndex];
            if (list.Count == 0) { logicPanel.AutoScrollMinSize = new Size(0, 0); return; }
            int maxY = list.Max(b => b.Location.Y + b.Height) + 100;
            logicPanel.AutoScrollMinSize = new Size(0, maxY);
        }

        private void SwitchMode(bool isScreenEditor)
        {
            isScreenEditorMode = isScreenEditor;

            selectedImageInfo = null;
            selectedImages.Clear();
            selectedParamIndex = -1;
            if (propertyGrid != null) propertyGrid.SelectedObject = null;

            if (!isScreenEditor)
            {
                currentLogicPageIndex = Math.Min(currentScreenPageIndex + 2, MAX_PAGES - 1);
            }
            else
            {
                if (currentScreenPageIndex < 1) currentScreenPageIndex = 1;
            }

            drawingPanel.Visible = isScreenEditor;
            navigationPanel.Visible = true;
            logicPanel.Visible = !isScreenEditor;

            if (btnFullRecovery != null) btnFullRecovery.Visible = !isScreenEditor && (currentLogicPageIndex < 2);
            if (btnCreateLogic != null) btnCreateLogic.Visible = !isScreenEditor;

            if (rightSplitContainer != null)
            {
                rightSplitContainer.Panel1Collapsed = !isScreenEditor;
            }

            statusLabel.Text = isScreenEditor ? "현재 모드: 화면 편집" : "현재 모드: 로직 편집";
            CenterDrawingPanel();
            UpdateLogicScrollSize();
            UpdatePageInfo();

            drawingPanel.Invalidate();
            if (logicPanel != null) logicPanel.Invalidate();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            currentImageToPlace?.Dispose();

            for (int i = 0; i < MAX_PAGES; i++)
            {
                foreach (var imageInfo in pages[i])
                {
                    imageInfo.Dispose();
                }
                pages[i].Clear();
                foreach (var block in logicPages[i])
                {
                    block.Image?.Dispose();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (statusLabel != null)
                statusLabel.Text = "Ready";
        }

        private void InitializeLeftToolStrip()
        {
            leftToolStrip = new ToolStrip();
            leftToolStrip.Width = 120;
            leftToolStrip.Dock = DockStyle.Left;

            ToolStripButton btn1 = new ToolStripButton("Screen 7 Inch"); 
            btn1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btn1.Click += (s, e) =>
            {
                drawingPanel.Size = new Size(800, 480);
                CenterDrawingPanel();
                if (statusLabel != null)
                    statusLabel.Text = "Workspace Size: 800 x 480";
            };
            leftToolStrip.Items.Add(btn1);

            ToolStripButton btn2 = new ToolStripButton("Screen 10 Inch");
            btn2.DisplayStyle = ToolStripItemDisplayStyle.Text;

            btn2.Click += (s, e) =>
            {
                drawingPanel.Size = new Size(800, 600);
                CenterDrawingPanel();
                if (statusLabel != null)
                    statusLabel.Text = "Workspace Size: 800 x 600";
            };
            leftToolStrip.Items.Add(btn2);

            ToolStripButton btnLoadImage = new ToolStripButton("Load Image");
            btnLoadImage.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnLoadImage.Click += BtnLoadImage_Click;
            leftToolStrip.Items.Add(btnLoadImage);

            ToolStripButton btnCreateCtImgButton = new ToolStripButton("CtImgButton");
            btnCreateCtImgButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateCtImgButton.Click += (s, e) => CreateLogicLinkedObject("CtImgButton", 61, 35, Color.FromArgb(200, 200, 200), "nDO_PUMP_SST", "nIMG_STOP", "");
            leftToolStrip.Items.Add(btnCreateCtImgButton);

            ToolStripButton btnCreateCtAniLamp = new ToolStripButton("CtAniLamp");
            btnCreateCtAniLamp.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateCtAniLamp.Click += (s, e) => {
                IOItem selected = (ioListBox.SelectedIndex >= 0) ? ioListBox.Items[ioListBox.SelectedIndex] as IOItem : lastSelectedIOItem;
                string selectedIo = (selected != null) ? selected.Name : "nDi_FAN_STA";
                CreateLogicLinkedObject("CtAniLamp", 40, 40, Color.ForestGreen, selectedIo, "nIMG_FAN_STA", "4");
            };
            leftToolStrip.Items.Add(btnCreateCtAniLamp);

            ToolStripButton btnCreateRectangle = new ToolStripButton("CtColorLamp");
            btnCreateRectangle.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateRectangle.Click += BtnCreateRectangle_Click;
            leftToolStrip.Items.Add(btnCreateRectangle);
            
            ToolStripButton btnCreateCtColorButton = new ToolStripButton("CtColorButton");
            btnCreateCtColorButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateCtColorButton.Click += BtnCreateCtColorButton_Click;
            leftToolStrip.Items.Add(btnCreateCtColorButton);

            ToolStripButton btnCreateSetBottom = new ToolStripButton("Create SetBottom");
            btnCreateSetBottom.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateSetBottom.Click += BtnCreateSetBottom_Click;
            leftToolStrip.Items.Add(btnCreateSetBottom);

            leftToolStrip.Items.Add(new ToolStripSeparator());

            ToolStripButton btnNewProject = new ToolStripButton("New Project");
            btnNewProject.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNewProject.Click += BtnNewProject_Click;
            leftToolStrip.Items.Add(btnNewProject);

            ToolStripButton btnSaveProject = new ToolStripButton("Save Project");
            btnSaveProject.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSaveProject.Click += BtnSaveProject_Click;
            leftToolStrip.Items.Add(btnSaveProject);

            ToolStripButton btnOpenProject = new ToolStripButton("Open Project");
            btnOpenProject.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpenProject.Click += BtnOpenProject_Click;
            leftToolStrip.Items.Add(btnOpenProject);

            ToolStripButton btnOpenCSV = new ToolStripButton("Open CSV");
            btnOpenCSV.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpenCSV.Click += BtnOpenCSV_Click;
            leftToolStrip.Items.Add(btnOpenCSV);

            leftToolStrip.Items.Add(new ToolStripSeparator());
            
            btnCreateLogic = new ToolStripButton("로직 생성");
            btnCreateLogic.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateLogic.Visible = true;
            btnCreateLogic.Click += BtnCreateLogic_Click;
            leftToolStrip.Items.Add(btnCreateLogic);

            this.Controls.Add(leftToolStrip);
        }

        private void BtnNewProject_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("현재 프로젝트를 초기화하고 새 프로젝트를 시작하시겠습니까?", "새 프로젝트", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int i = 0; i < MAX_PAGES; i++)
                {
                    foreach (var info in pages[i]) info.Dispose();
                    pages[i].Clear();
                    
                    foreach (var block in logicPages[i]) block.Dispose();
                    logicPages[i].Clear();
                    
                }

                PopulateDefaultLogic();

                selectedImageInfo = null;
                selectedImages.Clear();
                if (propertyGrid != null) propertyGrid.SelectedObject = null;

                currentScreenPageIndex = 1;
                currentLogicPageIndex = 0;
                ctColorButtonCount = 0;
                
                drawingPanel.Size = new Size(800, 600);
                CenterDrawingPanel();
                UpdatePageInfo();
                UpdateLogicScrollSize();

                drawingPanel.Invalidate();
                if (logicPanel != null) logicPanel.Invalidate();

                if (statusLabel != null) statusLabel.Text = "새 프로젝트가 시작되었습니다.";
            }
        }

        private void BtnCreateSetBottom_Click(object sender, EventArgs e)
        {
            string[] handles = { 
                "g_hTitle", "s_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", 
                "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10",
                "RunAlarmMid", "RunScheduleWeek", "RunSetting"
            };

            foreach (var hName in handles)
            {
                if (!ioItems.Any(i => i.Name == hName))
                {
                    ioItems.Add(new IOItem { Name = hName, Type = IOType.None });
                }
            }
            UpdateIOListBox();

            var screen2Items = pages[1];

            string[] autoHandles = { "g_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10" };
            int currentY = 55;
            foreach (var hName in autoHandles)
            {
                if (!screen2Items.Any(img => img.Name == hName))
                {
                    screen2Items.Add(new ImageInfo(new Point(11, currentY), 79, 29, Color.FromArgb(120, Color.Purple)) 
                    { 
                        Name = hName, 
                        IsResizableShape = true, 
                        ShowName = false,
                        FunctionName = "SetBottom"
                    });
                }
                currentY += 40;
            }

            string[] funButtons = { "RunAlarmMid", "RunScheduleWeek", "RunSetting" };
            int[] funYPos = { 480, 520, 559 };
            for (int i = 0; i < funButtons.Length; i++)
            {
                if (!screen2Items.Any(img => img.Name == funButtons[i]))
                {
                    screen2Items.Add(new ImageInfo(new Point(11, funYPos[i]), 79, 29, Color.FromArgb(120, Color.Purple)) 
                    { 
                        Name = funButtons[i], 
                        IsResizableShape = true, 
                        ShowName = false,
                        FunctionName = "SetBottom"
                    });
                }
            }

            var logic1List = logicPages[2];
            logic1List.Clear();

            string[] bHandles = { "g_hTitle", "s_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10" };
            string[] fNames = { "RunAlarmMid", "RunScheduleWeek", "RunSetting" };

            foreach (var item in screen2Items)
            {
                Color bColor = Color.FromArgb(150, 0, 136);
                if (!bHandles.Contains(item.Name) && !fNames.Contains(item.Name)) continue;

                string[] pParams = new string[] { "hTit", item.Location.X.ToString(), item.Location.Y.ToString(), item.Width.ToString(), item.Height.ToString(), item.Name };
                logic1List.Add(new ImageInfo(new Point(60, 40 + (logic1List.Count * 27)), 700, 25, bColor)
                {
                    IsLogicBlock = true, FunctionName = "SetBottom", Name = item.Name, Parameters = pParams
                });
            }
            
            UpdateLogicScrollSize();
            drawingPanel.Invalidate();
            if (statusLabel != null)
                statusLabel.Text = "하단 메뉴 버튼들이 자동으로 생성되었으며 로직 3페이지에 연동되었습니다.";
        }

        private void InitializePropertyGrid()
        {
            propertyGrid = new PropertyGrid();
            propertyGrid.Dock = DockStyle.Fill;
            propertyGrid.PropertySort = PropertySort.Categorized;
            propertyGrid.PropertyValueChanged += PropertyGrid_PropertyValueChanged;
            rightSplitContainer.Panel1.Controls.Add(propertyGrid);
        }

        private void InitializeRightPanel()
        {
            rightSplitContainer = new SplitContainer();
            rightSplitContainer.Dock = DockStyle.Right;
            rightSplitContainer.Width = 450;
            rightSplitContainer.MinimumSize = new Size(260, 0);
            rightSplitContainer.Orientation = Orientation.Horizontal;
            rightSplitContainer.SplitterWidth = 6;
            rightSplitContainer.SplitterDistance = (int)(this.ClientSize.Height * 0.6);
            this.Controls.Add(rightSplitContainer);

            Splitter rightPanelSplitter = new Splitter();
            rightPanelSplitter.Dock = DockStyle.Right;
            rightPanelSplitter.Width = 6;
            rightPanelSplitter.MinSize = 260;
            rightPanelSplitter.MinExtra = 120;
            rightPanelSplitter.BackColor = Color.Gainsboro;
            this.Controls.Add(rightPanelSplitter);

            Label lblIOListTitle = new Label();
            lblIOListTitle.Text = "  IO 아이템 리스트  ";
            lblIOListTitle.Dock = DockStyle.Top;
            lblIOListTitle.Height = 25;
            lblIOListTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblIOListTitle.BackColor = Color.LightSteelBlue;
            lblIOListTitle.Font = new Font(this.Font, FontStyle.Bold);

            ioListBox = new ListBox();
            ioListBox.Dock = DockStyle.Fill;
            ioListBox.Font = new Font("Consolas", 9f);
            ioListBox.HorizontalScrollbar = true;
            ioListBox.IntegralHeight = false;
            ioListBox.SelectedIndexChanged += IoListBox_SelectedIndexChanged;

            rightSplitContainer.Panel2.Controls.Add(ioListBox);
            rightSplitContainer.Panel2.Controls.Add(lblIOListTitle);

            UpdateIOListBox();
        }

        private void RightResizeGrip_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            isResizingRightPanel = true;
            rightPanelResizeStartX = Cursor.Position.X;
            rightPanelResizeStartWidth = rightSplitContainer.Width;
        }

        private void RightResizeGrip_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isResizingRightPanel) return;
            int delta = rightPanelResizeStartX - Cursor.Position.X;
            int maxWidth = Math.Max(260, this.ClientSize.Width - leftToolStrip.Width - 120);
            rightSplitContainer.Width = Math.Max(260, Math.Min(maxWidth, rightPanelResizeStartWidth + delta));
            CenterDrawingPanel();
        }

        private void RightResizeGrip_MouseUp(object sender, MouseEventArgs e)
        {
            isResizingRightPanel = false;
        }

        private void BtnCreateLogic_Click(object sender, EventArgs e)
        {
            int setImageVarCount = 1;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string titleText = txtLogicTitle.Text;
            if (!string.IsNullOrWhiteSpace(titleText) && !titleText.StartsWith("//")) titleText = "// " + titleText;
            sb.AppendLine(titleText);
            sb.AppendLine();

            var blocks = logicPages[0].Where(b => string.IsNullOrEmpty(b.FunctionName)).OrderBy(b => b.Location.Y).ToList();
            for (int i = 0; i < blocks.Count; i++)
            {
                sb.AppendLine(blocks[i].Name);
                if (i == 2 || i == 4) sb.AppendLine();
            }

            sb.AppendLine();

            sb.AppendLine("void InitUser( void)");
            sb.AppendLine("{");
            foreach (var block in logicPages[1].OrderBy(b => b.Location.Y))
            {
                if (!string.IsNullOrEmpty(block.FunctionName))
                {
                    int takeCount = 0;
                    if (block.FunctionName == "PASS_SW") takeCount = 4;
                    else if (block.FunctionName == "PASS_SB") takeCount = 2;
                    else if (block.FunctionName == "CtScrButton" || block.FunctionName == "CtFunButton" || block.FunctionName == "CtColorButton") takeCount = 6;
                    else if (block.FunctionName == "SetImage") takeCount = 4;
                    else if (block.FunctionName == "CtImgButton") takeCount = 7;
                    else if (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtAniLamp") takeCount = 8;
                    else takeCount = block.Parameters.Length;

                    if (takeCount == 8 && (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtAniLamp"))
                    {
                        string[] p = new string[8];
                        for (int k = 0; k < 8; k++)
                        {
                            p[k] = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                            if (k == 3 || k == 4) p[k] = "1";
                        }
                        sb.AppendLine($"\t{block.FunctionName}( {p[0]},\t{p[1]}, {p[2]}, {p[3]}, {p[4]},\t\t{p[5]},\t\t{p[6]}, {p[7]} );");
                    }
                    else
                    {
                        List<string> pList = new List<string>();
                        for (int k = 0; k < takeCount; k++) {
                            string val = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                            if ((block.FunctionName == "CtColorButton" || block.FunctionName == "CtImgButton") && (k == 3 || k == 4)) val = "1";
                            pList.Add(val);
                        }
                        string joinedParams = string.Join(", ", pList);
                        sb.AppendLine($"\t{block.FunctionName}( {joinedParams} );");
                    }
                }
            }
            sb.AppendLine("}");
            
            sb.AppendLine();


            sb.AppendLine("static void SetBottom( HANDLE hTit)");
            sb.AppendLine("{");
            foreach (var block in logicPages[2].Where(b => !string.IsNullOrEmpty(b.FunctionName)).OrderBy(b => b.Location.Y))
            {
                if (!string.IsNullOrEmpty(block.FunctionName))
                {
                    string actualFunc = block.FunctionName;
                    if (actualFunc == "SetBottom")
                    {
                        string target = (block.Parameters.Length > 5) ? block.Parameters[5] : "";
                        if (target == "g_hTitle" || target.StartsWith("s_hTitle")) actualFunc = "CtScrButton";
                        else actualFunc = "CtFunButton";
                    }

                    int takeCount = 0;
                    if (actualFunc == "PASS_SW") takeCount = 4;
                    else if (actualFunc == "PASS_SB") takeCount = 2;
                    else if (actualFunc == "CtScrButton" || actualFunc == "CtFunButton" || actualFunc == "CtColorButton") takeCount = 6;
                    else if (actualFunc == "SetImage") takeCount = 4;
                    else if (actualFunc == "CtImgButton") takeCount = 7;
                    else if (actualFunc == "CtColorLamp" || actualFunc == "CtAniLamp") takeCount = 8;
                    else takeCount = block.Parameters.Length;

                    if (takeCount == 8 && (actualFunc == "CtColorLamp" || actualFunc == "CtAniLamp"))
                    {
                        string[] p = new string[8];
                        for (int k = 0; k < 8; k++)
                        {
                            p[k] = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                            if (k == 3 || k == 4) p[k] = "1";
                        }
                        sb.AppendLine($"\t{actualFunc}( {p[0]},\t{p[1]}, {p[2]}, {p[3]}, {p[4]},\t\t{p[5]},\t\t{p[6]}, {p[7]} );");
                    }
                    else
                    {
                        List<string> pList = new List<string>();
                        for (int k = 0; k < takeCount; k++) {
                            string val = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                            if ((actualFunc == "CtColorButton" || actualFunc == "CtImgButton") && (k == 3 || k == 4)) val = "1";
                            pList.Add(val);
                        }
                        string joinedParams = string.Join(", ", pList);
                        sb.AppendLine($"\t{actualFunc}( {joinedParams} );");
                    }
                }
            }
            sb.AppendLine("}");
            sb.AppendLine();

            sb.AppendLine("// LCD 화면 초기화 처리 함수");
            sb.AppendLine("void InitUserLcd( void)");
            sb.AppendLine("{");

            var allLcdLogicItems = new List<ImageInfo>();
            for (int lp = 2; lp < MAX_PAGES; lp++)
            {
                allLcdLogicItems.AddRange(logicPages[lp]);
            }

            var lcdItemsGrouped = allLcdLogicItems
                .Where(b => (!string.IsNullOrEmpty(b.FunctionName) || !string.IsNullOrEmpty(b.Name)) && b.Parameters.Length > 0)
                .GroupBy(b => b.Parameters[0])
                .ToDictionary(g => g.Key, g => g.OrderBy(b => b.Location.Y).ToList());

            string[] pageHandles = { "g_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10" };

            int[] pageOrder = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 }; 

            foreach (int i in pageOrder)
            {
                int pageNum = i + 1;
                string currentHandle = pageHandles[i];

                if (pageNum != 1)
                {
                    sb.AppendLine($"////////////////////////////////////////////////////////  page -{pageNum} ////////////////////////");
                }

                if (lcdItemsGrouped.ContainsKey(currentHandle))
                {
                    foreach (var block in lcdItemsGrouped[currentHandle])
                    {
                        if (string.IsNullOrEmpty(block.FunctionName))
                        {
                            sb.AppendLine($"\t{block.Name}");
                            continue;
                        }

                        int takeCount = 0;
                        if (block.FunctionName == "PASS_SW") takeCount = 4;
                        else if (block.FunctionName == "PASS_SB") takeCount = 2;
                        else if (block.FunctionName == "CtScrButton" || block.FunctionName == "CtFunButton" || block.FunctionName == "CtColorButton") takeCount = 6;
                        else if (block.FunctionName == "SetImage") takeCount = 4;
                        else if (block.FunctionName == "CtImgButton") takeCount = 7;
                        else if (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtAniLamp" || block.FunctionName == "CtAniLamp2") takeCount = 8;
                        else takeCount = block.Parameters.Length;

                        if (block.FunctionName == "SetImage")
                        {
                            string pageHandle = (block.Parameters.Length > 0) ? block.Parameters[0] : "g_hTitle";
                            string target = (block.Parameters.Length > 1) ? block.Parameters[1] : "hget_suwi1";
                            string start = (block.Parameters.Length > 2) ? block.Parameters[2] : "98";
                            string end = (block.Parameters.Length > 3) ? block.Parameters[3] : "107";
                            string iVar = "i" + setImageVarCount++;

                            sb.AppendLine($"\tHANDLE {target} = CtImageLamp({pageHandle}, 165, 295, 1, 1, nAD_WT_Lv_IMG);");
                            sb.AppendLine($"\tSetImage( {target}, {start} );");
                            sb.AppendLine($"\tint {iVar};");
                            sb.AppendLine($"\tfor( {iVar}={start}; {iVar} < {end}; {iVar}++)");
                            sb.AppendLine($"\t\tAddImage( {target}, {iVar});");
                            continue;
                        }

                        if (takeCount == 8 && (block.FunctionName == "CtColorLamp" || block.FunctionName == "CtAniLamp" || block.FunctionName == "CtAniLamp2"))
                        {
                            string[] p = new string[8];
                            for (int k = 0; k < 8; k++)
                            {
                                p[k] = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                                if (k == 3 || k == 4) p[k] = "1";
                            }
                            sb.AppendLine($"\t{block.FunctionName}( {p[0]},\t{p[1]}, {p[2]}, {p[3]}, {p[4]},\t\t{p[5]},\t\t{p[6]}, {p[7]} );");
                        }
                        else
                        {
                            List<string> pList = new List<string>();
                            for (int k = 0; k < takeCount; k++) {
                                string val = (block.Parameters != null && block.Parameters.Length > k && !string.IsNullOrEmpty(block.Parameters[k])) ? block.Parameters[k] : "0";
                                if ((block.FunctionName == "CtColorButton" || block.FunctionName == "CtImgButton") && (k == 3 || k == 4)) val = "1";
                                pList.Add(val);
                            }
                            string joinedParams = string.Join(", ", pList);
                            sb.AppendLine($"\t{block.FunctionName}( {joinedParams} );");
                        }
                    }
                }
                sb.AppendLine();
            }

            sb.AppendLine("//////////////////////////////////////////////////////// setBottom  ///////////////////////////////////////////");
            
            var bottomHandles = logicPages[2]
                .Where(b => b.FunctionName == "CtScrButton" && b.Parameters.Length >= 6)
                .Select(b => b.Parameters[5])
                .Where(name => !string.IsNullOrEmpty(name) && (name == "g_hTitle" || name.StartsWith("s_hTitle")))
                .Distinct()
                .OrderBy(n => n == "g_hTitle" ? 0 : 1)
                .ThenBy(n => n.Length).ThenBy(n => n)
                .ToList();

            foreach (var handle in bottomHandles)
            {
                sb.AppendLine($"\tSetBottom({handle});");
            }

            sb.AppendLine();
            sb.AppendLine("}");

            sb.AppendLine();
            sb.AppendLine("// 맨 마지막 프로세스 유지");
            sb.AppendLine("void UserProMain( void)");
            sb.AppendLine("{");
            sb.AppendLine("}");

            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), "UserPro_Generated.c");
                File.WriteAllText(tempPath, sb.ToString(), System.Text.Encoding.Default);

                System.Diagnostics.Process.Start("notepad.exe", tempPath);

                if (statusLabel != null)
                    statusLabel.Text = "로직 소스가 메모장에 생성되었습니다.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("파일 생성 또는 메모장 실행 중 오류 발생: " + ex.Message);
            }
        }

        private void BtnOpenCSV_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV Files|*.csv";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadIOCsv(ofd.FileName);
                    UpdateIOListBox();
                }
            }
        }

        private void PropertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            if (selectedImageInfo != null &&
                (e.ChangedItem.PropertyDescriptor.Name == nameof(ImageProperties.StartImage) ||
                 e.ChangedItem.PropertyDescriptor.Name == nameof(ImageProperties.StopImage)))
            {
                if (selectedImageInfo.StartImage > 0 && selectedImageInfo.StopImage > 0)
                    selectedImageInfo.ImageCount = Math.Abs(selectedImageInfo.StopImage - selectedImageInfo.StartImage) + 1;
                else
                    selectedImageInfo.ImageCount = 0;

                ApplyCtAniLampImageRangeParameters(selectedImageInfo);
                propertyGrid.Refresh();
            }

            if (selectedImageInfo != null && isScreenEditorMode)
            {
                string searchName = (e.ChangedItem.PropertyDescriptor.Name == "Name") ? e.OldValue?.ToString() : selectedImageInfo.Name;
                string currentHandleName = GetHandleNameForPageIndex(currentScreenPageIndex);

                if (currentScreenPageIndex == 1)
                {
                    SyncSelectedImageToLogic();
                    var targets = logicPages[2].Where(b => b.FunctionName == "SetBottom" && b.Parameters.Length >= 6 && b.Parameters[5] == searchName).ToList();
                    foreach (var t in targets) { t.Parameters[5] = selectedImageInfo.Name; t.Name = selectedImageInfo.Name; }
                }
                
                if (selectedImageInfo.FunctionName == "CtColorLamp" || selectedImageInfo.FunctionName == "CtColorButton" || selectedImageInfo.FunctionName == "CtImgButton" || selectedImageInfo.FunctionName == "CtAniLamp" || selectedImageInfo.FunctionName == "SetBottom")
                {
                    SyncSelectedImageToLogic();
                }
            }
            drawingPanel.Invalidate();
            if (logicPanel != null && logicPanel.Visible) logicPanel.Invalidate();
        }

        private void BtnSaveProject_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Project Files|*.prj";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ProjectData data = new ProjectData
                    {
                        WorkspaceSize = drawingPanel.Size,
                        Images = new List<ImageItem>()
                        , LogicPageTitles = logicPageTitles.ToList(),
                        LogicImages = new List<ImageItem>()
                    };

                    for (int i = 0; i < MAX_PAGES; i++)
                    {
                        foreach (var info in pages[i])
                        {
                            ImageItem item = new ImageItem
                            {
                                PageIndex = i,
                                Name = info.Name,
                                ButtonName = info.ButtonName,
                                FunctionName = info.FunctionName,
                                Parameters = info.Parameters,
                                Location = info.Location,
                                IOType = info.IOType,
                                Memory = info.Memory,
                                Point = info.Point,
                                ShowName = info.ShowName,
                                IsLogicBlock = info.IsLogicBlock,
                                IsResizableShape = info.IsResizableShape,
                                StartImage = info.StartImage,
                                StopImage = info.StopImage,
                                ImageCount = info.ImageCount,
                                ShapeWidth = info.Width,
                                ShapeHeight = info.Height,
                                ShapeColorArgb = info.ShapeColor.ToArgb()
                            };

                            if (info.Image != null)
                            {
                                using (MemoryStream ms = new MemoryStream()) { info.Image.Save(ms, ImageFormat.Png); item.Base64Image = Convert.ToBase64String(ms.ToArray()); }
                            }
                            data.Images.Add(item);
                        }
                    }
                    
                    for (int i = 0; i < MAX_PAGES; i++)
                    {
                        foreach (var info in logicPages[i])
                        {
                            ImageItem item = new ImageItem {
                                PageIndex = i,
                                Name = info.Name,
                                ButtonName = info.ButtonName,
                                FunctionName = info.FunctionName,
                                Parameters = info.Parameters,
                                Location = info.Location,
                                IOType = info.IOType,
                                Memory = info.Memory,
                                Point = info.Point,
                                IsLogicBlock = info.IsLogicBlock,
                                StartImage = info.StartImage,
                                StopImage = info.StopImage,
                                ImageCount = info.ImageCount,
                                IsResizableShape = info.IsResizableShape,
                                ShapeWidth = info.Width,
                                ShapeHeight = info.Height,
                                ShapeColorArgb = info.ShapeColor.ToArgb()
                            };
                            data.LogicImages.Add(item);
                        }
                    }

                    XmlSerializer serializer = new XmlSerializer(typeof(ProjectData));
                    using (StreamWriter writer = new StreamWriter(sfd.FileName))
                    {
                        serializer.Serialize(writer, data);
                    }
                    if (statusLabel != null)
                        statusLabel.Text = "프로젝트가 성공적으로 저장되었습니다.";
                }
            }
        }

        private void BtnOpenProject_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Project Files|*.prj";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(ProjectData));
                    using (StreamReader reader = new StreamReader(ofd.FileName))
                    {
                        ProjectData data = (ProjectData)serializer.Deserialize(reader);

                        for (int i = 0; i < MAX_PAGES; i++)
                        {
                            foreach (var info in pages[i]) info.Image?.Dispose();
                            pages[i].Clear();
                            foreach (var info in logicPages[i]) info.Image?.Dispose();
                            logicPages[i].Clear();
                        }
                        selectedImageInfo = null;
                        propertyGrid.SelectedObject = null;

                        drawingPanel.Size = data.WorkspaceSize;
                        CenterDrawingPanel();

                        if (data.LogicPageTitles != null && data.LogicPageTitles.Count == MAX_PAGES)
                        {
                            logicPageTitles = data.LogicPageTitles.ToArray();
                        }

                        foreach (var item in data.Images)
                        {
                            ImageInfo info;
                            if (!string.IsNullOrEmpty(item.Base64Image))
                            {
                                byte[] bytes = Convert.FromBase64String(item.Base64Image);
                                using (MemoryStream ms = new MemoryStream(bytes))
                                {
                                    info = new ImageInfo(new Bitmap(ms), item.Location)
                                    {
                                        Name = item.Name,
                                        ButtonName = item.ButtonName,
                                        IOType = item.IOType,
                                        Memory = item.Memory,
                                        Point = item.Point,
                                        ShowName = item.ShowName,
                                        IsResizableShape = item.IsResizableShape,
                                        IsLogicBlock = item.IsLogicBlock,
                                        StartImage = item.StartImage,
                                        StopImage = item.StopImage,
                                        ImageCount = item.ImageCount
                                    };
                                    info.SetShapeSize(item.ShapeWidth, item.ShapeHeight);
                                }
                            }
                            else
                            {
                                info = new ImageInfo(item.Location, item.ShapeWidth, item.ShapeHeight, Color.FromArgb(item.ShapeColorArgb))
                                {
                                    Name = item.Name,
                                    ButtonName = item.ButtonName,
                                    FunctionName = item.FunctionName,
                                    Parameters = item.Parameters ?? new string[0],
                                    IOType = item.IOType,
                                    Memory = item.Memory,
                                    Point = item.Point,
                                    ShowName = item.ShowName,
                                    StartImage = item.StartImage,
                                    StopImage = item.StopImage,
                                    ImageCount = item.ImageCount,
                                    IsResizableShape = item.IsResizableShape,
                                    IsLogicBlock = item.IsLogicBlock
                                };
                            }
                            pages[item.PageIndex].Add(info);
                        }

                        if (data.LogicImages != null)
                        {
                            foreach (var item in data.LogicImages)
                            {
                                var info = new ImageInfo(item.Location, item.ShapeWidth, item.ShapeHeight, Color.FromArgb(item.ShapeColorArgb))
                                {
                                    Name = item.Name,
                                    ButtonName = item.ButtonName,
                                    FunctionName = item.FunctionName,
                                    Parameters = item.Parameters ?? new string[0],
                                    IOType = item.IOType,
                                    Memory = item.Memory,
                                    Point = item.Point,
                                    IsLogicBlock = item.IsLogicBlock,
                                    StartImage = item.StartImage,
                                    StopImage = item.StopImage,
                                    ImageCount = item.ImageCount,
                                    ShowName = true
                                };
                                logicPages[item.PageIndex].Add(info);
                            }
                        }
                    }
                    currentScreenPageIndex = 0;
                    selectedImages.Clear();
                    currentLogicPageIndex = 0;
                    UpdatePageInfo();
                    drawingPanel.Invalidate();
                    if (statusLabel != null)
                        statusLabel.Text = "프로젝트를 불러왔습니다.";
                }
            }
        }

        private void BtnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentImageToPlace?.Dispose();
                    nextImageName = Path.GetFileNameWithoutExtension(ofd.FileName);

                    using (Image tempImage = Image.FromFile(ofd.FileName))
                    { 
                        Bitmap bmp = new Bitmap(tempImage);
                        if (bmp.Width != 800) bmp.MakeTransparent();
                        
                        currentImageToPlace = bmp; 
                    }

                    ImageInfo newImage;
                    if (currentImageToPlace.Width == 800)
                    {
                        newImage = new ImageInfo(currentImageToPlace, new Point(0, 0)) { Name = nextImageName, IsResizableShape = true };
                        CurrentPageImages.Insert(0, newImage);
                        if (statusLabel != null)
                            statusLabel.Text = "이미지가 (0,0) 좌표에 자동으로 배치되었습니다.";
                    }
                    else
                    {
                        Point centerLocation = new Point(
                            (drawingPanel.Width - currentImageToPlace.Width) / 2,
                            (drawingPanel.Height - currentImageToPlace.Height) / 2
                        );
                        newImage = new ImageInfo(currentImageToPlace, centerLocation) { Name = nextImageName, IsResizableShape = true };
                        CurrentPageImages.Add(newImage);
                        if (statusLabel != null)
                            statusLabel.Text = $"이미지가 중앙({centerLocation.X}, {centerLocation.Y})에 배치되었습니다.";
                    }

                    currentImageToPlace = null;
                    
                    selectedImageInfo = newImage;
                    propertyGrid.SelectedObject = new ImageProperties(selectedImageInfo, drawingPanel.Invalidate, propertyGrid.Refresh);
                    drawingPanel.Invalidate();
                }
            }
        }

        private void BtnCreateRectangle_Click(object sender, EventArgs e)
        {
            CreateLogicLinkedObject("CtColorLamp", 44, 25, Color.FromArgb(0, 150, 150), "nAI_OUTSIDE_TEMP", "rgbLAMP_BACK", "rgbLAMP_TEXT");
        }

        private void BtnCreateCtColorButton_Click(object sender, EventArgs e)
        {
            CreateLogicLinkedObject("CtColorButton", 120, 25, Color.FromArgb(255, 255, 0), "nAD_LOGIC_TITLE_1", "rgbBTN_BACK", "rgbBTN_TEXT");
        }

        private void CreateLogicLinkedObject(string functionName, int width, int height, Color color, string baseIo, string backColor, string textColor)
        {
            currentImageToPlace?.Dispose();
            Point center = new Point((drawingPanel.Width - width) / 2 - 30, (drawingPanel.Height - height) / 2);
            
            string initialIo = baseIo;
            int count = 1;
            while (pages[currentScreenPageIndex].Any(img => img.Name == initialIo))
                initialIo = $"{baseIo}_{++count}";

            string handle = GetHandleNameForPageIndex(currentScreenPageIndex);
            
            string[] parameters;
            if (functionName == "CtColorButton" || functionName == "SetBottom") parameters = new string[] { handle, center.X.ToString(), center.Y.ToString(), width.ToString(), height.ToString(), initialIo };
            else if (functionName == "CtImgButton") parameters = new string[] { handle, center.X.ToString(), center.Y.ToString(), width.ToString(), height.ToString(), initialIo, backColor };
            else parameters = new string[] { handle, center.X.ToString(), center.Y.ToString(), width.ToString(), height.ToString(), initialIo, backColor, textColor };


            var screenObj = new ImageInfo(center, width, height, color)
            { 
                Name = initialIo, IsResizableShape = true, IsLogicBlock = false, FunctionName = functionName, Parameters = parameters 
            };
            pages[currentScreenPageIndex].Add(screenObj);
            selectedImageInfo = screenObj;
            propertyGrid.SelectedObject = new ImageProperties(selectedImageInfo, drawingPanel.Invalidate, propertyGrid.Refresh);
            
            int logicPageIndex = currentScreenPageIndex + 2;
            var targetLogicList = logicPages[logicPageIndex];
            var logicObj = new ImageInfo(new Point(30, 40 + (targetLogicList.Count * 27)), 700, 25, color)
            {
                IsLogicBlock = true, FunctionName = functionName, Name = initialIo, Parameters = (string[])parameters.Clone()
            };
            targetLogicList.Add(logicObj);
            
            UpdateLogicScrollSize();
            drawingPanel.Invalidate();

            if (functionName == "CtColorButton")
            {
                ctColorButtonCount++;
                var setImageObj = new ImageInfo(new Point(30, 40 + (targetLogicList.Count * 27)), 700, 25, Color.FromArgb(200, 150, 100))
                {
                    IsLogicBlock = true, FunctionName = "SetImage", Name = "", Parameters = new string[] { handle, "hget_suwi" + ctColorButtonCount, "98", "107" }
                };
                targetLogicList.Add(setImageObj);

                UpdateLogicScrollSize();
            }

            if (logicPanel != null && logicPanel.Visible) logicPanel.Invalidate();
            if (statusLabel != null) statusLabel.Text = $"{functionName} created and linked to Logic Page 4.";
        }

        private string GetHandleNameForPageIndex(int pageIndex)
        {
            if (pageIndex == 0) return "g_hTitle";
            if (pageIndex >= 1 && pageIndex <= 9) return $"s_hTitle{pageIndex + 1}";
            return "g_hTitle";
        }

        private void InitializeDrawingPanel()
        {
            drawingPanel = new Panel();
            drawingPanel.BackColor = Color.White;
            drawingPanel.Size = new Size(800, 600);
            drawingPanel.Anchor = AnchorStyles.None;
            drawingPanel.BorderStyle = BorderStyle.FixedSingle;

            imageContextMenu = new ContextMenuStrip();
            bringToFrontMenuItem = new ToolStripMenuItem("맨 앞으로 가져오기");
            sendToBackMenuItem = new ToolStripMenuItem("맨 뒤로 보내기");
            assignIOMenuItem = new ToolStripMenuItem("IO 할당");
            deleteMenuItem = new ToolStripMenuItem("삭제");
            alignLeftRightMenuItem = new ToolStripMenuItem("좌우 정렬");
            alignTopBottomMenuItem = new ToolStripMenuItem("상하 정렬");
            toggleNameMenuItem = new ToolStripMenuItem("이름 감추기");

            bringToFrontMenuItem.Click += BringToFront_Click;
            sendToBackMenuItem.Click += SendToBack_Click;
            deleteMenuItem.Click += DeleteImage_Click;
            toggleNameMenuItem.Click += ToggleName_Click;

            alignLeftRightMenuItem.Click += AlignLeftRight_Click;
            alignTopBottomMenuItem.Click += AlignTopBottom_Click;

            imageContextMenu.Items.Add(assignIOMenuItem);
            imageContextMenu.Items.Add(new ToolStripSeparator());
            imageContextMenu.Items.Add(toggleNameMenuItem);
            imageContextMenu.Items.Add(new ToolStripSeparator());
            imageContextMenu.Items.Add(alignLeftRightMenuItem);
            imageContextMenu.Items.Add(alignTopBottomMenuItem);
            imageContextMenu.Items.Add(bringToFrontMenuItem);
            imageContextMenu.Items.Add(sendToBackMenuItem);
            imageContextMenu.Items.Add(deleteMenuItem);
            drawingPanel.ContextMenuStrip = imageContextMenu;

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, drawingPanel, new object[] { true });

            drawingPanel.Paint += DrawingPanel_Paint;
            drawingPanel.MouseClick += DrawingPanel_MouseClick;
            drawingPanel.MouseDown += DrawingPanel_MouseDown;
            drawingPanel.MouseDoubleClick += DrawingPanel_MouseDoubleClick;
            drawingPanel.MouseMove += DrawingPanel_MouseMove; 
            drawingPanel.MouseUp += DrawingPanel_MouseUp; 

            this.Controls.Add(drawingPanel);
            this.Resize += (s, e) => CenterDrawingPanel();
        }

        private void InitializeNavigation()
        {
            navigationPanel = new Panel { Height = 40, BackColor = Color.Transparent };
            
            btnPrevPage = new Button { Text = "◀", Size = new Size(40, 30), BackColor = Color.LightGray };
            btnPrevPage.Click += (s, e) => ChangePage(-1);

            btnNextPage = new Button { Text = "▶", Size = new Size(40, 30), BackColor = Color.LightGray };
            btnNextPage.Click += (s, e) => ChangePage(1);

            lblPageInfo = new Label { 
                TextAlign = ContentAlignment.MiddleRight, 
                ForeColor = Color.White, 
                Font = new Font(this.Font, FontStyle.Bold),
                Width = 120
            };

            navigationPanel.Controls.Add(btnPrevPage);
            navigationPanel.Controls.Add(btnNextPage);
            navigationPanel.Controls.Add(lblPageInfo);
            this.Controls.Add(navigationPanel);
            UpdatePageInfo();
        }

        private void ChangePage(int delta)
        {
            if (isScreenEditorMode)
            {
                int target = currentScreenPageIndex + delta;
                selectedImages.Clear();
                if (target >= 1 && target < MAX_PAGES)
                {
                    currentScreenPageIndex = target;
                    selectedImageInfo = null;
                    propertyGrid.SelectedObject = null;
                    UpdatePageInfo();
                    drawingPanel.Invalidate();
                    if (statusLabel != null) statusLabel.Text = $"화면 편집 Page {currentScreenPageIndex + 1}로 이동했습니다.";
                }
            }
            else
            {
                int target = currentLogicPageIndex + delta;
                if (target >= 0 && target < MAX_PAGES)
                {
                    currentLogicPageIndex = target;
                    selectedImageInfo = null;
                    propertyGrid.SelectedObject = null;
                    UpdatePageInfo();
                    logicPanel.Invalidate();
                    if (statusLabel != null) statusLabel.Text = $"로직 편집 Page {currentLogicPageIndex + 1}로 이동했습니다.";
                }
            }
        }

        private void UpdatePageInfo()
        {
            if (isScreenEditorMode)
            {
                lblPageInfo.Text = $"화면 Page {currentScreenPageIndex + 1} / {MAX_PAGES}";
                if (rightSplitContainer != null) rightSplitContainer.Panel2Collapsed = false;
            }
            else
            {
                lblPageInfo.Text = $"로직 Page {currentLogicPageIndex + 1} / {MAX_PAGES}";
                if (txtLogicTitle != null) txtLogicTitle.Text = logicPageTitles[currentLogicPageIndex];
                UpdateLogicScrollSize();

            if (btnFullRecovery != null)
                btnFullRecovery.Visible = (currentLogicPageIndex < 2);

            if (rightSplitContainer != null)
            {
                rightSplitContainer.Panel2Collapsed = (currentLogicPageIndex == 0);
            }
            }
        }

        private void PopulateAssignIOMenu()
        {
            assignIOMenuItem.DropDownItems.Clear();
            foreach (var item in ioItems)
            {
                var menuItem = new ToolStripMenuItem(item.Name);
                menuItem.Click += (s, e) =>
                {
                    if (selectedImageInfo == null) return;
                    selectedImageInfo.Name = item.Name;
                    selectedImageInfo.IOType = item.Type;
                    selectedImageInfo.Memory = item.Memory;
                    selectedImageInfo.Point = item.Point;
                    propertyGrid.Refresh();
                    drawingPanel.Invalidate();
                };
                assignIOMenuItem.DropDownItems.Add(menuItem);
            }
        }

        private void UpdateIOListBox()
        {
            if (ioListBox == null) return;
            if (ioItems == null)
                ioItems = new List<IOItem>();

            ioListBox.BeginUpdate();
            ioListBox.Items.Clear();
            foreach (var item in ioItems)
            {
                if (item != null) ioListBox.Items.Add(item);
            }
            ioListBox.DisplayMember = null;
            ioListBox.EndUpdate();

            if (statusLabel != null)
                statusLabel.Text = $"CSV 파일 로드 완료: {(ioItems?.Count ?? 0)}개의 IO 아이템이 로드되었습니다.";
        }

        private void IoListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ioListBox.SelectedIndex >= 0)
                lastSelectedIOItem = ioListBox.Items[ioListBox.SelectedIndex] as IOItem;

            if (selectedImageInfo != null && propertyGrid != null && ioListBox.SelectedItem is IOItem matched)
            {
                if (logicPanel.Visible && selectedImageInfo.IsLogicBlock && selectedParamIndex != -1)
                {
                    if (selectedParamIndex < selectedImageInfo.Parameters.Length)
                    {
                        selectedImageInfo.Parameters[selectedParamIndex] = matched.Name;
                    }
                }
                else if (logicPanel.Visible && selectedImageInfo.IsLogicBlock && selectedParamIndex == -1)
                {
                    string fn = selectedImageInfo.FunctionName;
                    if (UsesIoParameterAtIndex5(fn) && selectedImageInfo.Parameters.Length > 5)
                    {
                        selectedImageInfo.Parameters[5] = matched.Name;
                        selectedImageInfo.Name = matched.Name;
                    }
                }
                else
                {
                    string previousName = selectedImageInfo.Name;
                    selectedImageInfo.Name = matched.Name;
                    selectedImageInfo.IOType = matched.Type;
                    selectedImageInfo.Memory = matched.Memory;
                    selectedImageInfo.Point = matched.Point;

                    if (UsesIoParameterAtIndex5(selectedImageInfo.FunctionName) &&
                        selectedImageInfo.Parameters != null &&
                        selectedImageInfo.Parameters.Length > 5)
                    {
                        selectedImageInfo.Parameters[5] = matched.Name;
                        if (isScreenEditorMode)
                            SyncSelectedImageToLogic(selectedImageInfo, previousName);
                    }
                }

                propertyGrid.Refresh();
                
                if (drawingPanel.Visible) drawingPanel.Invalidate();
                else if (logicPanel.Visible) logicPanel.Invalidate();
            }
        }

        private void DrawingPanel_MouseDown(object sender, MouseEventArgs e)
        {
            bool isCtrlPressed = (Control.ModifierKeys & Keys.Control) == Keys.Control;
            bool objectClicked = false;

            if (!isCtrlPressed)
            {
                selectedImages.Clear();
            }

            if (currentImageToPlace == null && e.Button == MouseButtons.Left)
            {
                for (int i = CurrentPageImages.Count - 1; i >= 0; i--)
                {
                    var info = CurrentPageImages[i];
                    if (info.Width == 800) continue;

                    if (new Rectangle(info.Location, new Size(info.Width, info.Height)).Contains(e.Location))
                    {
                        selectedImageInfo = info;
                        if (!selectedImages.Contains(info))
                            selectedImages.Add(info);
                        
                        dragOffset = new Point(e.X - info.Location.X, e.Y - info.Location.Y);
                        propertyGrid.SelectedObject = new ImageProperties(selectedImageInfo, drawingPanel.Invalidate, propertyGrid.Refresh);
                        objectClicked = true;
                        break;
                    }
                }

                if (!objectClicked && !isCtrlPressed)
                {
                    isSelecting = true;
                    selectionRect = new Rectangle(e.Location, new Size(0, 0));
                    selectedImageInfo = null;
                    propertyGrid.SelectedObject = null;
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                for (int i = CurrentPageImages.Count - 1; i >= 0; i--)
                {
                    var info = CurrentPageImages[i];
                    if (info.Width == 800) continue;

                    if (new Rectangle(info.Location, new Size(info.Width, info.Height)).Contains(e.Location))
                    {
                        selectedImageInfo = info;
                        propertyGrid.SelectedObject = new ImageProperties(selectedImageInfo, drawingPanel.Invalidate, propertyGrid.Refresh);
                        break;
                    }
                }

                if (selectedImageInfo != null) PopulateAssignIOMenu();

                bringToFrontMenuItem.Enabled = (selectedImageInfo != null && selectedImageInfo.Width != 800);
                sendToBackMenuItem.Enabled = (selectedImageInfo != null);
                assignIOMenuItem.Enabled = (selectedImageInfo != null);
                deleteMenuItem.Enabled = (selectedImageInfo != null);
                toggleNameMenuItem.Enabled = (selectedImageInfo != null);
                alignLeftRightMenuItem.Enabled = (selectedImages.Count > 1);
                alignTopBottomMenuItem.Enabled = (selectedImages.Count > 1);

                if (selectedImageInfo != null)
                {
                    PopulateAssignIOMenu();
                    toggleNameMenuItem.Text = selectedImageInfo.ShowName ? "이름 감추기" : "이름 보이기";
                }
            }
            else if (e.Button == MouseButtons.Left && selectedImageInfo == null)
            {
                propertyGrid.SelectedObject = null;
            }
            drawingPanel.Invalidate();
        }

        private void DrawingPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                int x = Math.Min(selectionRect.X, e.X);
                int y = Math.Min(selectionRect.Y, e.Y);
                int width = Math.Abs(selectionRect.X - e.X);
                int height = Math.Abs(selectionRect.Y - e.Y);
                selectionRect = new Rectangle(x, y, width, height);
                drawingPanel.Invalidate();
                return;
            }

            if (selectedImageInfo != null && e.Button == MouseButtons.Left && selectedImages.Contains(selectedImageInfo))
            {
                if (selectedImageInfo.Width == 800) return;

                int dx = e.X - dragOffset.X - selectedImageInfo.Location.X;
                int dy = e.Y - dragOffset.Y - selectedImageInfo.Location.Y;

                if (dx != 0 || dy != 0)
                {
                    foreach (var img in selectedImages)
                    {
                        if (img.Width == 800) continue;
                        img.Location = new Point(img.Location.X + dx, img.Location.Y + dy);
                        SyncSelectedImageToLogic(img);
                    }
                }

                drawingPanel.Invalidate();
                propertyGrid.Refresh(); 
            }
        }

        private static void ApplyCtAniLampImageRangeParameters(ImageInfo info)
        {
            if (info == null || info.FunctionName != "CtAniLamp" || info.Parameters == null || info.Parameters.Length < 8)
                return;

            if (info.StartImage <= 0 || info.StopImage <= 0)
                return;

            int firstImage = Math.Min(info.StartImage, info.StopImage);
            int imageCount = Math.Abs(info.StopImage - info.StartImage) + 1;
            info.Parameters[6] = firstImage.ToString();
            info.Parameters[7] = imageCount.ToString();
            info.ImageCount = imageCount;
        }

        private void SyncSelectedImageToLogic(ImageInfo targetInfo = null, string previousName = null)
        {
            var img = targetInfo ?? selectedImageInfo;
            if (img == null) return;

            string handle = GetHandleNameForPageIndex(currentScreenPageIndex);
            string matchName = previousName ?? img.Name;
            ApplyCtAniLampImageRangeParameters(img);

            if (currentScreenPageIndex == 1)
            {
                var targets = logicPages[2].Where(b =>
                    b.FunctionName == "SetBottom" &&
                    b.Parameters.Length >= 6 && b.Parameters[5] == matchName).ToList();

                foreach (var t in targets)
                {
                    t.Parameters[1] = img.Location.X.ToString();
                    t.Parameters[2] = img.Location.Y.ToString();
                    t.Parameters[3] = img.Width.ToString();
                    t.Parameters[4] = img.Height.ToString();
                    t.Parameters[5] = img.Name;
                    t.Name = img.Name;

                    if (img.FunctionName == "CtAniLamp" && t.Parameters.Length >= 8 && img.StartImage > 0 && img.StopImage > 0)
                    {
                        t.Parameters[6] = Math.Min(img.StartImage, img.StopImage).ToString();
                        t.Parameters[7] = img.ImageCount.ToString();
                    }
                }
            }

            int targetLogicIdx = currentScreenPageIndex + 2;
            if (targetLogicIdx < MAX_PAGES)
            {
                var targets = logicPages[targetLogicIdx].Where(b =>
                    b.FunctionName == img.FunctionName &&
                    b.Parameters.Length > 0 &&
                    b.Parameters[0] == handle &&
                    (b.Name == matchName || (b.Parameters.Length > 5 && b.Parameters[5] == matchName))).ToList();

                foreach (var t in targets)
                {
                    t.Parameters[1] = img.Location.X.ToString();
                    t.Parameters[2] = img.Location.Y.ToString();
                    t.Parameters[3] = img.Width.ToString();
                    t.Parameters[4] = img.Height.ToString();
                    t.Name = img.Name;
                    if (UsesIoParameterAtIndex5(img.FunctionName) && t.Parameters.Length > 5)
                        t.Parameters[5] = img.Parameters.Length > 5 ? img.Parameters[5] : img.Name;

                    if (img.FunctionName == "CtAniLamp" && t.Parameters.Length >= 8 && img.StartImage > 0 && img.StopImage > 0)
                    {
                        t.Parameters[6] = Math.Min(img.StartImage, img.StopImage).ToString();
                        t.Parameters[7] = img.ImageCount.ToString();
                    }
                }
            }
        }

        private void AlignLeftRight_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null && selectedImages.Count > 1)
            {
                int referenceX = selectedImageInfo.Location.X;
                foreach (var img in selectedImages)
                {
                    if (img != selectedImageInfo && img.Width != 800)
                    {
                        img.Location = new Point(referenceX, img.Location.Y);
                        SyncSelectedImageToLogic(img);
                    }
                }
                drawingPanel.Invalidate();
            }
        }

        private void AlignTopBottom_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null && selectedImages.Count > 1)
            {
                int referenceY = selectedImageInfo.Location.Y;
                foreach (var img in selectedImages)
                {
                    if (img != selectedImageInfo && img.Width != 800)
                    {
                        img.Location = new Point(img.Location.X, referenceY);
                        SyncSelectedImageToLogic(img);
                    }
                }
                drawingPanel.Invalidate();
            }
        }

        private void ToggleName_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null)
            {
                selectedImageInfo.ShowName = !selectedImageInfo.ShowName;
                drawingPanel.Invalidate();
                propertyGrid.Refresh();
            }
        }

        private void DrawingPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                isSelecting = false;
                foreach (var info in CurrentPageImages)
                {
                    if (info.Width == 800) continue;
                    Rectangle imgRect = new Rectangle(info.Location, new Size(info.Width, info.Height));
                    if (selectionRect.IntersectsWith(imgRect))
                    {
                        if (!selectedImages.Contains(info)) selectedImages.Add(info);
                    }
                }
                drawingPanel.Invalidate();
            }
        }

        private void BringToFront_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null)
            {
                CurrentPageImages.Remove(selectedImageInfo);
                CurrentPageImages.Add(selectedImageInfo);
                drawingPanel.Invalidate();
                propertyGrid.SelectedObject = null;
                selectedImageInfo = null;
            }
        }

        private void SendToBack_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null)
            {
                CurrentPageImages.Remove(selectedImageInfo);
                
                int insertIndex = 0;
                while (insertIndex < CurrentPageImages.Count && CurrentPageImages[insertIndex].Width == 800)
                {
                    insertIndex++;
                }
                
                CurrentPageImages.Insert(insertIndex, selectedImageInfo);
                drawingPanel.Invalidate();
                propertyGrid.SelectedObject = null;
                selectedImageInfo = null;
            }
        }

        private void DeleteImage_Click(object sender, EventArgs e)
        {
            if (selectedImageInfo != null)
            {
                string deletedName = selectedImageInfo.Name;
                string deletedFunctionName = selectedImageInfo.FunctionName;
                CurrentPageImages.Remove(selectedImageInfo);

                if (isScreenEditorMode)
                {
                    int targetLogicIdx = currentScreenPageIndex + 2;
                    string handle = GetHandleNameForPageIndex(currentScreenPageIndex);

                    if (deletedFunctionName == "SetBottom")
                    {
                        var targets = logicPages[2].Where(b =>
                            (b.FunctionName == "SetBottom") &&
                            b.Parameters.Length >= 6 && b.Parameters[5] == deletedName).ToList();

                        foreach (var target in targets)
                        {
                            logicPages[0].Remove(target);
                        }
                    }
                    if (deletedFunctionName == "CtColorLamp" || deletedFunctionName == "CtColorButton" ||
                        deletedFunctionName == "CtImgButton" || deletedFunctionName == "CtAniLamp" ||
                        deletedFunctionName == "CtAniLamp2")
                    {
                    var targets = logicPages[targetLogicIdx].Where(b =>
                            b.Parameters.Length > 0 && b.Parameters[0] == handle && b.Name == deletedName).ToList();

                        foreach (var target in targets)
                        {
                        logicPages[targetLogicIdx].Remove(target);
                        }
                    }
                    
                    if (deletedFunctionName == "CtColorButton")
                    {
                        var setImageTargets = logicPages[targetLogicIdx].Where(b =>
                            b.FunctionName == "SetImage" &&
                            b.Name == "" &&
                            b.Parameters.Length > 0 && 
                            b.Parameters[0] == handle).ToList();

                        foreach (var setImageTarget in setImageTargets)
                        {
                            logicPages[targetLogicIdx].Remove(setImageTarget);
                        }
                    }

                    var sortedList2 = logicPages[2].OrderBy(b => b.Location.Y).ToList();
                    for (int k = 0; k < sortedList2.Count; k++)
                    {
                        sortedList2[k].Location = new Point(sortedList2[k].Location.X, 40 + (k * 27));
                    }
                    var sortedListTarget = logicPages[targetLogicIdx].OrderBy(b => b.Location.Y).ToList();
                    for (int k = 0; k < sortedListTarget.Count; k++)
                    {
                        sortedListTarget[k].Location = new Point(sortedListTarget[k].Location.X, 40 + (k * 27));
                    }
                    UpdateLogicScrollSize();
                    if (logicPanel != null && logicPanel.Visible) logicPanel.Invalidate();
                }

                selectedImageInfo = null;
                propertyGrid.SelectedObject = null;
                drawingPanel.Invalidate();
            }
        }

        private void DrawingPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (currentImageToPlace != null)
            {
                CurrentPageImages.Add(new ImageInfo(currentImageToPlace, e.Location) { Name = nextImageName });
                currentImageToPlace = null;
                drawingPanel.Invalidate();
                if (statusLabel != null)
                    statusLabel.Text = $"Image placed at: {e.Location.X}, {e.Location.Y}. Load another image or continue.";
                propertyGrid.SelectedObject = null;
                selectedImageInfo = null;
            }
        }

        private void DrawingPanel_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (isScreenEditorMode && e.Button == MouseButtons.Left)
            {
                foreach (var info in CurrentPageImages)
                {
                    if (info.Width == 800 && new Rectangle(info.Location, new Size(info.Width, info.Height)).Contains(e.Location))
                    {
                        selectedImageInfo = info;
                        selectedImages.Clear();
                        selectedImages.Add(info);
                        propertyGrid.SelectedObject = new ImageProperties(selectedImageInfo, drawingPanel.Invalidate, propertyGrid.Refresh);
                        drawingPanel.Invalidate();
                        break;
                    }
                }
            }
        }

        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            foreach (var imageInfo in CurrentPageImages)
            {
                if (imageInfo.Image != null)
                {
                    e.Graphics.DrawImage(imageInfo.Image, imageInfo.Location.X, imageInfo.Location.Y, imageInfo.Width, imageInfo.Height);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(imageInfo.ShapeColor))
                    {
                        e.Graphics.FillRectangle(brush, imageInfo.Location.X, imageInfo.Location.Y, imageInfo.Width, imageInfo.Height);
                    }
                    e.Graphics.DrawRectangle(Pens.Black, imageInfo.Location.X, imageInfo.Location.Y, imageInfo.Width - 1, imageInfo.Height - 1);
                }

                if (imageInfo.ShowName && !string.IsNullOrEmpty(imageInfo.Name))
                {
                    using (Font boldFont = new Font(this.Font, FontStyle.Bold))
                    {
                        float yPos = imageInfo.Location.Y < 20 ? imageInfo.Location.Y + 5 : imageInfo.Location.Y - 15;
                        e.Graphics.DrawString(imageInfo.Name, boldFont, Brushes.Black, imageInfo.Location.X, yPos);
                    }
                }
            }

            using (Pen selectionPen = new Pen(Color.Blue, 2))
            {
                selectionPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                foreach (var img in selectedImages)
                {
                    Rectangle rect = new Rectangle(img.Location, new Size(img.Width, img.Height));
                    e.Graphics.DrawRectangle(selectionPen, rect);
                }
                
                if (selectedImageInfo != null)
                {
                    selectionPen.Color = Color.Orange;
                    e.Graphics.DrawRectangle(selectionPen, new Rectangle(selectedImageInfo.Location, new Size(selectedImageInfo.Width, selectedImageInfo.Height)));
                }
            }

            if (isSelecting)
            {
                using (Pen marqueePen = new Pen(Color.Gray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                {
                    e.Graphics.DrawRectangle(marqueePen, selectionRect);
                    using (Brush marqueeBrush = new SolidBrush(Color.FromArgb(50, Color.LightBlue)))
                    {
                        e.Graphics.FillRectangle(marqueeBrush, selectionRect);
                    }
                }
            }
        }

        private void CenterDrawingPanel()
        {
            if (drawingPanel != null && leftToolStrip != null && rightSplitContainer != null && statusStrip != null && navigationPanel != null && mainMenuStrip != null)
            {
                int availableWidth = this.ClientSize.Width - leftToolStrip.Width - rightSplitContainer.Width;
                int availableHeight = this.ClientSize.Height - statusStrip.Height - mainMenuStrip.Height;

                drawingPanel.Location = new Point(
                    leftToolStrip.Width + (availableWidth - drawingPanel.Width) / 2,
                    mainMenuStrip.Height + (availableHeight - drawingPanel.Height) / 2
                );

                if (logicPanel != null)
                {
                    logicPanel.Size = new Size(800, 600);
                    logicPanel.Location = new Point(
                        leftToolStrip.Width + (availableWidth - 800) / 2,
                        mainMenuStrip.Height + (availableHeight - 600) / 2
                    );
                }

                if (btnFullRecovery != null)
                {
                    btnFullRecovery.Location = new Point(
                        logicPanel.Right - btnFullRecovery.Width - 30,
                        logicPanel.Bottom - btnFullRecovery.Height - 10
                    );
                }

                Panel activePanel = (logicPanel != null && logicPanel.Visible) ? logicPanel : drawingPanel;
                navigationPanel.Location = new Point(activePanel.Left, activePanel.Top - 40);
                navigationPanel.Width = activePanel.Width;

                btnPrevPage.Location = new Point(0, 5);
                btnNextPage.Location = new Point(navigationPanel.Width - 40, 5);
                lblPageInfo.Location = new Point(navigationPanel.Width - 165, 10);
            }
        }

        private void InitializeStatusBar()
        {
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusStrip.Items.Add(statusLabel);
            statusStrip.Dock = DockStyle.Bottom;
            this.Controls.Add(statusStrip);
        }

        private void PopulateDefaultLogic()
        {
            for (int i = 0; i < MAX_PAGES; i++)
            {
                logicPageTitles[i] = $"로직 페이지 {i + 1}";
                logicPages[i].Clear();
            }

            logicPageTitles[0] = "Header Logic";
            string[] handleList = { 
                "#include \"UserPro.h\"", "#include \"PointSc.h\"", "#include \"Keypad.h\"",
                "extern HANDLE g_hTitle;", "extern struct tm* g_pCurrTime;",
                "HANDLE s_hTitle;", "HANDLE s_hTitle2;", "HANDLE s_hTitle3;", "HANDLE s_hTitle4;", "HANDLE s_hTitle5;", "HANDLE s_hTitle6;", "HANDLE s_hTitle7;", "HANDLE s_hTitle8;", "HANDLE s_hTitle9;", "HANDLE s_hTitle10;"
            };
            for (int i = 0; i < handleList.Length; i++) {
                logicPages[0].Add(new ImageInfo(new Point(60, 40 + (i * 27)), 220, 25, Color.FromArgb(0, 122, 204)) { Name = handleList[i], IsLogicBlock = true });
            }

            logicPageTitles[1] = "PASS SW/SB Logic";
            var p2 = logicPages[1];
            for (int i = 0; i < 30; i++) {
                p2.Add(new ImageInfo(new Point(60, 40 + (i * 27)), 700, 25, Color.FromArgb(43, 87, 151)) { 
                    IsLogicBlock = true, FunctionName = "PASS_SW", Name = $"PASS_SW_{i+1}",
                    Parameters = new string[] { "nAD_Point", "nSW_Point", "0", "0" }
                });
            }
            for (int i = 0; i < 30; i++) {
                p2.Add(new ImageInfo(new Point(60, 40 + (30 * 27) + (i * 27)), 700, 25, Color.FromArgb(43, 87, 151)) {
                    IsLogicBlock = true, FunctionName = "PASS_SB", Name = $"PASS_SB_{i+1}",
                    Parameters = new string[] { "nBD_Point", "nSB_Point" }
                });
            }

            logicPageTitles[2] = "SetBottom Logic";
            string[] baseHandles = { 
                "s_hTitle", "s_hTitle2", "s_hTitle3", "s_hTitle4", "s_hTitle5", 
                "s_hTitle6", "s_hTitle7", "s_hTitle8", "s_hTitle9", "s_hTitle10",
                "RunAlarmMid", "RunScheduleWeek", "RunSetting" 
            };
            foreach (var h in baseHandles) {
                if (!ioItems.Any(it => it.Name == h)) ioItems.Add(new IOItem { Name = h, Type = IOType.None });
            }
            UpdateIOListBox();

            for (int i = 2; i < MAX_PAGES; i++)
            {
                logicPageTitles[i] = $"화면 {i - 1}번 페이지 로직 연동";
            }
        }
    }

    [Serializable]
    public class ProjectData
    {
        public Size WorkspaceSize { get; set; }
        public List<ImageItem> Images { get; set; } = new List<ImageItem>();
        public List<string> LogicPageTitles { get; set; } = new List<string>();
        public List<ImageItem> LogicImages { get; set; } = new List<ImageItem>();
    }

    [Serializable]
    public class ImageItem
    {
        public int PageIndex { get; set; }
        public string Name { get; set; }
        public string ButtonName { get; set; }
        public string FunctionName { get; set; }
        public string[] Parameters { get; set; }
        public Point Location { get; set; }
        public Form1.IOType IOType { get; set; }
        public int Memory { get; set; }
        public int Point { get; set; }
        public bool ShowName { get; set; }
        public string Base64Image { get; set; }
        public bool IsLogicBlock { get; set; }
        public bool IsResizableShape { get; set; }
        public int StartImage { get; set; }
        public int StopImage { get; set; }
        public int ImageCount { get; set; }
        public int ShapeWidth { get; set; }
        public int ShapeHeight { get; set; }
        public int ShapeColorArgb { get; set; }
    }
}
