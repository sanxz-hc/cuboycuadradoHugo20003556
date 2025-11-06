namespace cuboycuadradoHugo20003556
{
    public partial class MainPage : ContentPage
    {
		private readonly LocalDbService _dbService;
		private int _editResultadoId;

		public MainPage(LocalDbService dbService)
		{
			InitializeComponent();
			_dbService = dbService;
			Task.Run(async () => listView.ItemsSource = await _dbService.GetResultado());
		}

		private async void Calcular_Clicked(object sender, EventArgs e)
		{
			double num = double.Parse(numero.Text);
			double cuadrado = Math.Pow(num, 2);
			double cubo = Math.Pow(num, 3);
			labelcuadrado.Text = cuadrado.ToString();
			labelcubo.Text = cubo.ToString();

			if (_editResultadoId == 0)
			{
				await _dbService.Create(new Resultado
				{
					Numero = numero.Text,
					Cuadrado = labelcuadrado.Text,
					Cubo = labelcubo.Text
				});
			}
			else
			{
				await _dbService.Udpate(new Resultado
				{
					Id = _editResultadoId,
					Numero = numero.Text,
					Cuadrado = labelcuadrado.Text,
					Cubo = labelcubo.Text
				});
				_editResultadoId = 0;
			}
			numero.Text = string.Empty;
			labelcuadrado.Text = string.Empty;
			labelcubo.Text = string.Empty;

			listView.ItemsSource = await _dbService.GetResultado();
		}

		private async void listView_ItemTapped(object sender, ItemTappedEventArgs e)
		{
			var resultado = (Resultado)e.Item;
			var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");
			switch (action)
			{
				case "Edit":
					_editResultadoId = resultado.Id;
					numero.Text = resultado.Numero;
					labelcuadrado.Text = resultado.Cuadrado;
					labelcubo.Text = resultado.Cubo;
					break;
				case "Delete":
					await _dbService.Delete(resultado);
					listView.ItemsSource = await _dbService.GetResultado();
					break;
			}
		}
    }

}
