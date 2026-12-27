import '../../domain/models/app_exceptions.dart';

abstract final class AppStrings {
  static const cancel = 'Cancelar';
  static const edit = 'Editar';
  static const delete = 'Eliminar';
  static const newLabel = 'Nuevo';
  static const update = 'Actualizar';
  static const required = 'Requerido';
  static const total = 'Total';
  static String guaranies(String amount) => 'Gs. $amount';
  static String quantityOf(int quantity) => 'x$quantity';
  static const cannotBeUndone = 'Esta acción no se puede deshacer.';

  static const appTitle = 'Fix Log';
  static const lightMode = 'Modo claro';
  static const darkMode = 'Modo oscuro';
  static const logout = 'Cerrar sesión';
  static const logoutConfirmation = '¿Estás seguro que deseas cerrar sesión?';
  static const exit = 'Salir';
  static const customersTab = 'Clientes';
  static const expensesTab = 'Gastos';
  static const reportsTab = 'Reportes';

  static const email = 'Correo electrónico';
  static const enterYourEmail = 'Ingresa tu correo';
  static const password = 'Contraseña';
  static const enterYourPassword = 'Ingresa tu contraseña';

  static const welcome = 'Bienvenido';
  static const loginSubtitle = 'Inicia sesión para continuar';
  static const login = 'Ingresar';
  static const noAccountYet = '¿No tienes cuenta? ';
  static const createAccount = 'Crear cuenta';

  static const registerTitle = 'Crear cuenta';
  static const newAccount = 'Nueva cuenta';
  static const registerSubtitle = 'Completa los datos para registrarte';
  static const passwordMinLength = 'Mínimo 6 caracteres';
  static const register = 'Registrar';
  static const alreadyHaveAccount = '¿Ya tienes cuenta? ';
  static const signIn = 'Iniciar sesión';

  static const noCustomers = 'Sin clientes';
  static const noCustomersSubtitle = 'Agrega tu primer cliente con el botón +';
  static const deleteCustomerTitle = 'Eliminar cliente';
  static String deleteCustomerConfirmation(String name) =>
      '¿Eliminar a "$name"? $cannotBeUndone';
  static const editCustomer = 'Editar cliente';
  static const newCustomer = 'Nuevo cliente';
  static const fullName = 'Nombre completo';
  static const enterName = 'Ingresa el nombre';
  static const enterEmail = 'Ingresa el correo';
  static const phoneNumber = 'Teléfono';
  static const enterPhoneNumber = 'Ingresa el teléfono';
  static const saveCustomer = 'Guardar cliente';

  static const noExpenses = 'Sin gastos';
  static const noExpensesSubtitle = 'Registra tu primer gasto con el botón +';
  static const deleteExpenseTitle = 'Eliminar gasto';
  static String deleteExpenseConfirmation(String title) =>
      '¿Eliminar "$title"? $cannotBeUndone';
  static const editExpense = 'Editar gasto';
  static const newExpense = 'Nuevo gasto';
  static const title = 'Título';
  static const enterTitle = 'Ingresa el título';
  static const details = 'Detalles';
  static const enterDetails = 'Ingresa los detalles';
  static const priceInGs = 'Precio (Gs.)';
  static const quantity = 'Cantidad';
  static const saveExpense = 'Guardar gasto';

  static const noReports = 'Sin reportes';
  static const noReportsSubtitle = 'Crea tu primer reporte con el botón +';
  static const deleteReportTitle = 'Eliminar reporte';
  static const deleteReportConfirmation =
      '¿Eliminar este reporte? $cannotBeUndone';
  static const completed = 'Completado';
  static const pending = 'Pendiente';
  static const paid = 'Pagado';
  static const unpaid = 'Sin pagar';
  static const editReport = 'Editar reporte';
  static const newReport = 'Nuevo reporte';
  static const customer = 'Cliente';
  static const selectCustomer = 'Seleccionar cliente';
  static const loadingCustomers = 'Cargando clientes…';
  static const selectACustomer = 'Selecciona un cliente';
  static const workDetails = 'Detalles del trabajo';
  static const workCostInGs = 'Costo del trabajo (Gs.)';
  static const enterCost = 'Ingresa el costo';
  static const date = 'Fecha';
  static const status = 'Estado';
  static const completedSubtitleOn = 'El servicio fue completado';
  static const completedSubtitleOff = 'Pendiente de completar';
  static const paidSubtitleOn = 'El servicio fue pagado';
  static const paidSubtitleOff = 'Pendiente de pago';
  static const saveReport = 'Guardar reporte';
  static const searchCustomerHint = 'Buscar por nombre, email o teléfono…';
  static const noResults = 'Sin resultados';

  static const unexpectedErrorFallback =
      'Algo salió mal. Reinicia la aplicación.';
  static const unexpectedError =
      'Ocurrió un error inesperado. Inténtalo de nuevo.';

  /// Message of each error code, from the API or from the app itself.
  static const errorMessages = {
    'NETWORK_UNAVAILABLE':
        'Sin conexión. Verifica tu red e inténtalo de nuevo.',
    'REQUEST_TIMEOUT':
        'El servidor tardó demasiado en responder. Inténtalo de nuevo.',
    'VALIDATION_FAILED': 'Revisa los datos ingresados.',
    'INVALID_CREDENTIALS': 'El correo o la contraseña son incorrectos.',
    'EMAIL_ALREADY_REGISTERED':
        'Ya existe una cuenta con ese correo electrónico.',
    'USER_NOT_FOUND': 'El usuario no fue encontrado.',
    'CUSTOMER_NOT_FOUND': 'El cliente no fue encontrado.',
    'EXPENSE_NOT_FOUND': 'El gasto no fue encontrado.',
    'REPORT_NOT_FOUND': 'El reporte no fue encontrado.',
    'MALFORMED_REQUEST': unexpectedError,
    'AUTHENTICATION_REQUIRED': 'Sesión expirada. Inicia sesión de nuevo.',
    'ACCESS_DENIED': 'No tienes permiso para esta acción.',
    'RESOURCE_NOT_FOUND': 'El recurso solicitado no existe.',
    'METHOD_NOT_ALLOWED': unexpectedError,
    'UNSUPPORTED_MEDIA_TYPE': unexpectedError,
    'TOO_MANY_REQUESTS':
        'Demasiados intentos. Espera un momento e inténtalo de nuevo.',
    'REQUEST_REJECTED': unexpectedError,
    'INTERNAL_SERVER_ERROR': 'Error del servidor. Inténtalo más tarde.',
  };

  /// Message of each rule a field can break.
  static const fieldErrorMessages = {
    'REQUIRED': 'es obligatorio',
    'INVALID_EMAIL': 'no es un correo válido',
    'TOO_SHORT': 'es demasiado corto',
    'TOO_LONG': 'es demasiado largo',
    'OUT_OF_RANGE': 'está fuera del rango permitido',
    'INVALID_VALUE': 'no es válido',
  };

  static const _fieldLabels = {
    'name': fullName,
    'email': email,
    'password': password,
    'phoneNumber': phoneNumber,
    'title': title,
    'details': details,
    'price': priceInGs,
    'quantity': quantity,
    'customerId': customer,
    'cost': workCostInGs,
  };

  /// Explains [exception] to the user, with one line per invalid field.
  static String describeError(AppException exception) {
    final message = errorMessages[exception.code] ?? unexpectedError;
    if (exception is! ValidationException) return message;

    final fieldLines = exception.fieldErrorCodes.entries.map((fieldError) {
      final label = _fieldLabels[fieldError.key] ?? fieldError.key;
      final reason =
          fieldErrorMessages[fieldError.value] ??
          fieldErrorMessages['INVALID_VALUE'];
      return '$label: $reason';
    });
    return [message, ...fieldLines].join('\n');
  }
}
