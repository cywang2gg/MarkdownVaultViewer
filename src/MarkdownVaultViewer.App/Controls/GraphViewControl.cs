using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;
using MarkdownVaultViewer.Core.Models;

namespace MarkdownVaultViewer.App.Controls;

public class GraphViewControl : UserControl
{
    private readonly Canvas _canvas;
    private List<GraphNode> _nodes = new();
    private List<GraphEdge> _edges = new();
    
    public GraphViewControl()
    {
        _canvas = new Canvas
        {
            Background = new SolidColorBrush(Color.FromRgb(250, 250, 250))
        };
        
        Content = _canvas;
    }
    
    public void RenderGraph(List<NoteFile> notes)
    {
        _canvas.Children.Clear();
        _nodes.Clear();
        _edges.Clear();
        
        // 建立節點
        foreach (var note in notes)
        {
            _nodes.Add(new GraphNode
            {
                Note = note,
                X = RandomPosition(),
                Y = RandomPosition()
            });
        }
        
        // 建立連結
        foreach (var node in _nodes)
        {
            foreach (var link in node.Note.Links)
            {
                var targetNode = _nodes.FirstOrDefault(n => n.Note.Title == link.TargetPage);
                if (targetNode != null)
                {
                    _edges.Add(new GraphEdge
                    {
                        Source = node,
                        Target = targetNode
                    });
                }
            }
        }
        
        // 繪製連結
        foreach (var edge in _edges)
        {
            var line = new Line
            {
                X1 = edge.Source.X,
                Y1 = edge.Source.Y,
                X2 = edge.Target.X,
                Y2 = edge.Target.Y,
                Stroke = new SolidColorBrush(Color.FromRgb(102, 126, 234)),
                StrokeThickness = 1
            };
            _canvas.Children.Add(line);
        }
        
        // 繪製節點
        foreach (var node in _nodes)
        {
            var ellipse = new Ellipse
            {
                Width = 30,
                Height = 30,
                Fill = new SolidColorBrush(Color.FromRgb(102, 126, 234)),
                Stroke = Brushes.White,
                StrokeThickness = 2
            };
            
            Canvas.SetLeft(ellipse, node.X - 15);
            Canvas.SetTop(ellipse, node.Y - 15);
            _canvas.Children.Add(ellipse);
            
            // 標籤
            var label = new TextBlock
            {
                Text = node.Note.Title,
                FontSize = 10,
                Foreground = new SolidColorBrush(Color.FromRgb(50, 50, 50))
            };
            
            Canvas.SetLeft(label, node.X - 20);
            Canvas.SetTop(label, node.Y + 20);
            _canvas.Children.Add(label);
        }
    }
    
    private double RandomPosition()
    {
        return 50 + new Random().NextDouble() * 300;
    }
}

public class GraphNode
{
    public NoteFile Note { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
}

public class GraphEdge
{
    public GraphNode Source { get; set; }
    public GraphNode Target { get; set; }
}