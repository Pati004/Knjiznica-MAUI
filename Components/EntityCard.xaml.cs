using System.Windows.Input;

namespace Knjiznica_MAUI.Components;

public partial class EntityCard : ContentView
{
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(EntityCard), string.Empty);

    public static readonly BindableProperty SubtitleProperty =
        BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(EntityCard), string.Empty,
            propertyChanged: (bindable, oldValue, newValue) =>
            {
                if (bindable is EntityCard card)
                    card.HasSubtitle = !string.IsNullOrWhiteSpace(newValue?.ToString());
            });

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(nameof(Description), typeof(string), typeof(EntityCard), string.Empty,
            propertyChanged: (bindable, oldValue, newValue) =>
            {
                if (bindable is EntityCard card)
                    card.HasDescription = !string.IsNullOrWhiteSpace(newValue?.ToString());
            });

    public static readonly BindableProperty AdditionalInfoProperty =
        BindableProperty.Create(nameof(AdditionalInfo), typeof(string), typeof(EntityCard), string.Empty,
            propertyChanged: (bindable, oldValue, newValue) =>
            {
                if (bindable is EntityCard card)
                    card.HasAdditionalInfo = !string.IsNullOrWhiteSpace(newValue?.ToString());
            });

    public static readonly BindableProperty EntityDataProperty =
        BindableProperty.Create(nameof(EntityData), typeof(object), typeof(EntityCard), null);

    public static readonly BindableProperty EditCommandProperty =
        BindableProperty.Create(nameof(EditCommand), typeof(ICommand), typeof(EntityCard), null);

    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(EntityCard), null);

    public static readonly BindableProperty CardBackgroundColorProperty =
        BindableProperty.Create(nameof(CardBackgroundColor), typeof(Color), typeof(EntityCard), Colors.White);

    public static readonly BindableProperty ShowEditButtonProperty =
        BindableProperty.Create(nameof(ShowEditButton), typeof(bool), typeof(EntityCard), true);

    public static readonly BindableProperty ShowDeleteButtonProperty =
        BindableProperty.Create(nameof(ShowDeleteButton), typeof(bool), typeof(EntityCard), true);

    public static readonly BindableProperty HasSubtitleProperty =
        BindableProperty.Create(nameof(HasSubtitle), typeof(bool), typeof(EntityCard), false);

    public static readonly BindableProperty HasDescriptionProperty =
        BindableProperty.Create(nameof(HasDescription), typeof(bool), typeof(EntityCard), false);

    public static readonly BindableProperty HasAdditionalInfoProperty =
        BindableProperty.Create(nameof(HasAdditionalInfo), typeof(bool), typeof(EntityCard), false);

    public EntityCard()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string AdditionalInfo
    {
        get => (string)GetValue(AdditionalInfoProperty);
        set => SetValue(AdditionalInfoProperty, value);
    }

    public object EntityData
    {
        get => GetValue(EntityDataProperty);
        set => SetValue(EntityDataProperty, value);
    }

    public ICommand EditCommand
    {
        get => (ICommand)GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    public ICommand DeleteCommand
    {
        get => (ICommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public Color CardBackgroundColor
    {
        get => (Color)GetValue(CardBackgroundColorProperty);
        set => SetValue(CardBackgroundColorProperty, value);
    }

    public bool ShowEditButton
    {
        get => (bool)GetValue(ShowEditButtonProperty);
        set => SetValue(ShowEditButtonProperty, value);
    }

    public bool ShowDeleteButton
    {
        get => (bool)GetValue(ShowDeleteButtonProperty);
        set => SetValue(ShowDeleteButtonProperty, value);
    }

    public bool HasSubtitle
    {
        get => (bool)GetValue(HasSubtitleProperty);
        set => SetValue(HasSubtitleProperty, value);
    }

    public bool HasDescription
    {
        get => (bool)GetValue(HasDescriptionProperty);
        set => SetValue(HasDescriptionProperty, value);
    }

    public bool HasAdditionalInfo
    {
        get => (bool)GetValue(HasAdditionalInfoProperty);
        set => SetValue(HasAdditionalInfoProperty, value);
    }
}