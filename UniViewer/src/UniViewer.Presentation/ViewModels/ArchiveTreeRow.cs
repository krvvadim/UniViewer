using CommunityToolkit.Mvvm.ComponentModel;
using UniViewer.Application.DTOs;

namespace UniViewer.Presentation.ViewModels;

/// <summary>
/// One visible row in the flattened archive tree. Wraps an <see cref="ArchiveTreeNode"/>
/// with the per-row UI state (depth-based indentation, expand/collapse) the tree
/// CollectionView needs in order to render a single virtualisable list.
/// </summary>
public sealed partial class ArchiveTreeRow(ArchiveTreeNode node, int depth) : ObservableObject
{
    // Material Icons codepoints — kept here so the XAML template can stay declarative.
    private const string ExpandMoreGlyph   = "";
    private const string ChevronRightGlyph = "";

    public ArchiveTreeNode Node { get; } = node;

    public int Depth { get; } = depth;

    public Thickness Indent { get; } = new Thickness(depth * 18, 0, 0, 0);

    public bool IsDirectory => Node.IsDirectory;

    public bool HasChildren => Node.IsDirectory && Node.Children.Count > 0;

    public string Name => Node.Name;

    public long SizeBytes => Node.SizeBytes;

    [ObservableProperty]
    private bool _isExpanded;

    /// <summary>Material Icons glyph for the leading chevron / spacer.</summary>
    public string ChevronGlyph =>
        !HasChildren ? string.Empty :
        IsExpanded   ? ExpandMoreGlyph
                     : ChevronRightGlyph;

    partial void OnIsExpandedChanged(bool value) => OnPropertyChanged(nameof(ChevronGlyph));
}
