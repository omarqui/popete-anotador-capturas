// ----------------------------------------------------------------------------
//  Intro del primer uso: las ilustraciones de la izquierda, con las medidas de
//  la maqueta (docs/superpowers/specs/2026-11-28-intro-maqueta.html).
//
//  Lo que dibujan (una captura, las marcas de Popete, teclas físicas, la burbuja
//  de un chat) lleva colores fijos, como las anotaciones (nota 11): son cosas que
//  se muestran, no la interfaz. Los textos sueltos sobre el lienzo, el logo y el
//  propio lienzo sí van por recurso, para que se lean en los dos temas.
// ----------------------------------------------------------------------------
partial class IntroWindow
{
    static readonly Brush Blanco = Fixed(0xFF, 0xFF, 0xFF);
    static readonly Brush Rojo = Fixed(0xE5, 0x13, 0x2A);      // el primer color de las muestras
    static readonly Brush Amarillo = Fixed(0xF4, 0xC4, 0x00);  // el segundo
    static readonly Brush Tinta = Fixed(0x1B, 0x1B, 0x1F);
    static readonly Brush FilaGris = Fixed(0xE7, 0xE9, 0xEE);
    static readonly Brush BordeCaptura = Fixed(0xE1, 0xE3, 0xE8);
    static readonly Brush PestanaGris = Fixed(0xC9, 0xCD, 0xD5);
    static readonly Brush BordeTecla = Fixed(0xD6, 0xD9, 0xE0);
    static readonly Brush FondoBurbuja = Fixed(0xED, 0xED, 0xEB);
    static readonly Brush TextoBurbuja = Fixed(0x2B, 0x2B, 0x2B);

    static Brush Fixed(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    /// <summary>La columna izquierda: lienzo de puntos con borde a la derecha, el logo y la escena del paso.</summary>
    FrameworkElement SceneFrame(out FrameworkElement art)
    {
        art = _step switch { 0 => WelcomeScene(), 1 => ShortcutScene(), _ => TryScene() };

        // Logo: el cuadro de 48 px del .ico a 24 DIP (nítido hasta el 200 %) y «Popete»
        var icon = new Image { Source = AppInfo.LargeIcon(48), Width = 24, Height = 24, VerticalAlignment = VerticalAlignment.Center };
        RenderOptions.SetBitmapScalingMode(icon, BitmapScalingMode.HighQuality);
        var brand = new StackPanel { Orientation = Orientation.Horizontal };
        brand.Children.Add(icon);
        brand.Children.Add(new TextBlock { Text = AppInfo.Name, FontSize = 13, FontWeight = FontWeights.SemiBold, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });

        var canvas = new Canvas();
        canvas.Children.Add(art);
        Put(canvas, brand, 20, 18);

        var frame = new Border { Child = canvas, BorderThickness = new Thickness(0, 0, 1, 0), ClipToBounds = true };
        frame.SetResourceReference(Border.BackgroundProperty, "Lienzo");
        frame.SetResourceReference(Border.BorderBrushProperty, "Borde");
        return frame;
    }

    // ------------------------------------------------------------------ escenas
    /// <summary>Paso 1: una captura con un rectángulo rojo, su número y la tarjeta de la idea.</summary>
    static Canvas WelcomeScene()
    {
        var scene = new Canvas();
        var capture = Capture(232, 150, (18, 90, 0), (42, 0, 14), (62, 0, 14), (82, 0, 60), (102, 0, 14), (122, 0, 110));
        Put(capture, Mark(212, 24, 2.5), 8, 53);
        Put(scene, Shadowed(capture, 6, 22, 8, 0.14), 34, 132);
        Put(scene, Badge("1", Rojo, Blanco), 26, 174);

        var dot = new System.Windows.Shapes.Ellipse { Width = 12, Height = 12, Fill = Rojo, VerticalAlignment = VerticalAlignment.Center };
        var head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 2) };
        head.Children.Add(dot);
        head.Children.Add(new TextBlock { Text = T.Actual.IdeasTitulo, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = Tinta, Margin = new Thickness(5, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        var body = new StackPanel();
        body.Children.Add(head);
        body.Children.Add(new TextBlock { Text = T.Actual.IntroEscenaIdea1, FontSize = 11, LineHeight = 14, TextWrapping = TextWrapping.Wrap, Foreground = Tinta });
        var card = new Border { Child = body, Width = 150, Padding = new Thickness(9, 7, 9, 7), Background = Blanco, CornerRadius = new CornerRadius(6) };
        Put(scene, Shadowed(card, 6, 16, 4, 0.16), 110, 298);
        return scene;
    }

    /// <summary>Paso 2: las teclas Win + Shift + S y el texto debajo.</summary>
    static Canvas ShortcutScene()
    {
        var scene = new Canvas();
        Put(scene, PhysicalKey("Win"), 30, 170);
        Put(scene, Plus(), 96, 182);
        Put(scene, PhysicalKey("Shift"), 116, 170);
        Put(scene, Plus(), 198, 182);
        Put(scene, PhysicalKey("S"), 218, 170);

        var caption = new TextBlock
        {
            Text = T.Actual.IntroEscenaAtajo,
            Width = 240,
            FontSize = 13,
            LineHeight = 18,
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
        };
        caption.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        Put(scene, caption, 30, 240);
        return scene;
    }

    /// <summary>Paso 3: la captura con el 1, una flecha amarilla con el 2 y la burbuja del chat con las dos ideas.</summary>
    static Canvas TryScene()
    {
        var scene = new Canvas();
        var capture = Capture(180, 118, (16, 70, 0), (38, 0, 14), (58, 0, 50), (78, 0, 14), (98, 0, 90));
        Put(capture, Mark(160, 22, 2.5), 8, 30);
        Put(scene, Shadowed(capture, 6, 22, 8, 0.14), 22, 70);
        Put(scene, Badge("1", Rojo, Blanco), 14, 92);

        // Flecha de 70 px girada -28° desde su inicio, con la punta como en la maqueta
        var arrow = new Canvas { RenderTransform = new RotateTransform(-28, 0, 1.25) };
        Put(arrow, new System.Windows.Shapes.Rectangle { Width = 70, Height = 2.5, Fill = Amarillo }, 0, 0);
        arrow.Children.Add(new System.Windows.Shapes.Polygon
        {
            Points = new PointCollection { new Point(62, -4.75), new Point(72, 1.25), new Point(62, 7.25) },
            Fill = Amarillo,
        });
        Put(scene, arrow, 118, 214);
        Put(scene, Badge("2", Amarillo, Tinta), 96, 204);

        var shot = new Canvas();
        Put(shot, Mark(70, 12, 2), 8, 10);
        var preview = new Border { Child = shot, Height = 46, Background = Blanco, CornerRadius = new CornerRadius(8), Margin = new Thickness(0, 0, 0, 6) };
        var body = new StackPanel();
        body.Children.Add(preview);
        body.Children.Add(new TextBlock
        {
            Text = $"1. {T.Actual.IntroEscenaIdea1}\n2. {T.Actual.IntroEscenaIdea2}",
            FontSize = 10.5,
            LineHeight = 14,
            TextWrapping = TextWrapping.Wrap,
            Foreground = TextoBurbuja,
        });
        var bubble = new Border { Child = body, Width = 170, Padding = new Thickness(8), Background = FondoBurbuja, CornerRadius = new CornerRadius(14) };
        Put(scene, Shadowed(bubble, 14, 18, 6, 0.12), 110, 270);
        return scene;
    }

    // ------------------------------------------------------------------ ilustraciones de los modos (paso 2)
    /// <summary>«En el lugar»: una captura con el borde de Popete encima, donde estaba.</summary>
    static FrameworkElement InPlaceIllustration()
    {
        var grid = new Grid();
        grid.Children.Add(At(new Border { Width = 110, Height = 38, Background = Blanco, BorderBrush = BordeCaptura, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6) }, 14, 10));
        // El borde de la captura en el lugar es el acento del tema, como en la app
        var frame = new Border { Width = 60, Height = 20, BorderThickness = new Thickness(2), CornerRadius = new CornerRadius(2) };
        frame.SetResourceReference(Border.BorderBrushProperty, "Acento");
        grid.Children.Add(At(frame, 30, 18));
        return grid;
    }

    /// <summary>«En pestañas»: una tira de pestañas con la elegida y la captura en el editor.</summary>
    static FrameworkElement TabsIllustration()
    {
        var grid = new Grid();
        grid.Children.Add(new Border { Height = 8, Background = BordeCaptura, CornerRadius = new CornerRadius(2), Margin = new Thickness(10, 8, 10, 0), VerticalAlignment = VerticalAlignment.Top });
        grid.Children.Add(At(new Border { Width = 30, Height = 8, Background = PestanaGris, CornerRadius = new CornerRadius(2) }, 10, 8));
        grid.Children.Add(At(new Border { Width = 80, Height = 28, Background = Blanco, BorderBrush = BordeCaptura, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6) }, 28, 22));
        return grid;
    }

    // ------------------------------------------------------------------ piezas
    static void Put(Canvas canvas, UIElement element, double left, double top)
    {
        Canvas.SetLeft(element, left);
        Canvas.SetTop(element, top);
        canvas.Children.Add(element);
    }

    /// <summary>En una Grid, arriba a la izquierda en (left, top).</summary>
    static FrameworkElement At(FrameworkElement element, double left, double top)
    {
        element.HorizontalAlignment = HorizontalAlignment.Left;
        element.VerticalAlignment = VerticalAlignment.Top;
        element.Margin = new Thickness(left, top, 0, 0);
        return element;
    }

    /// <summary>
    /// Una captura en blanco con filas grises. Cada fila: (arriba, ancho, margen derecho); con
    /// ancho 0 llega hasta el margen derecho. Todas empiezan a 14 px del borde izquierdo.
    /// </summary>
    static Canvas Capture(double width, double height, params (double top, double width, double right)[] rows)
    {
        var capture = new Canvas { Width = width, Height = height };
        foreach (var (top, w, right) in rows)
            Put(capture, new Border { Width = w > 0 ? w : width - 14 - right, Height = 7, Background = FilaGris, CornerRadius = new CornerRadius(3) }, 14, top);
        return capture;
    }

    /// <summary>El rectángulo rojo de Popete.</summary>
    static Border Mark(double width, double height, double thickness) => new Border
    {
        Width = width,
        Height = height,
        BorderBrush = Rojo,
        BorderThickness = new Thickness(thickness),
        CornerRadius = new CornerRadius(2),
    };

    /// <summary>El número de Popete: círculo de color con anillo blanco de 2 px.</summary>
    static FrameworkElement Badge(string number, Brush fill, Brush text)
    {
        var badge = new Border
        {
            Width = 26,
            Height = 26,
            CornerRadius = new CornerRadius(13),
            Background = Blanco,
            Padding = new Thickness(2),
            Margin = new Thickness(-2), // el anillo queda por fuera, como el box-shadow de la maqueta
            Child = new Border
            {
                CornerRadius = new CornerRadius(11),
                Background = fill,
                Child = new TextBlock
                {
                    Text = number,
                    FontFamily = new FontFamily("Segoe UI"),
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = text,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                },
            },
        };
        return badge;
    }

    /// <summary>Una tecla física: blanca, con el borde de abajo más grueso.</summary>
    static FrameworkElement PhysicalKey(string text)
    {
        var key = new Border
        {
            Height = 46,
            MinWidth = 46,
            Padding = new Thickness(12, 0, 12, 0),
            CornerRadius = new CornerRadius(8),
            Background = Blanco,
            BorderBrush = BordeTecla,
            BorderThickness = new Thickness(1, 1, 1, 4),
            Child = new TextBlock
            {
                Text = text,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Foreground = Tinta,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            },
        };
        return Shadowed(key, 8, 16, 6, 0.10);
    }

    static TextBlock Plus()
    {
        var plus = new TextBlock { Text = "+", FontFamily = new FontFamily("Segoe UI"), FontSize = 18, FontWeight = FontWeights.SemiBold };
        plus.SetResourceReference(TextBlock.ForegroundProperty, "TextoSecundario");
        return plus;
    }

    /// <summary>
    /// Con sombra, pero la sombra va en un rectángulo aparte detrás: un efecto sobre el elemento
    /// mismo haría que sus textos se dibujen sin ClearType.
    /// </summary>
    static Grid Shadowed(FrameworkElement content, double radius, double blur, double depth, double opacity)
    {
        var shadow = new Border
        {
            Background = (content as Border)?.Background ?? Blanco, // del color del contenido: la burbuja no es blanca
            CornerRadius = new CornerRadius(radius),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = blur,
                ShadowDepth = depth,
                Direction = 270,
                Opacity = opacity,
                Color = Colors.Black,
            },
        };
        var grid = new Grid();
        grid.Children.Add(shadow);
        if (content is Canvas canvas) // la captura: el fondo blanco con esquinas va en la sombra
        {
            grid.Width = canvas.Width;
            grid.Height = canvas.Height;
        }
        grid.Children.Add(content);
        return grid;
    }
}
