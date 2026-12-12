using QueueLess.DTOs;
using QueueLess.DTOs.Auth;

/*
================================================================================
 IAuthService - Interface Explanation
================================================================================

1. What is an interface?
   An interface is a contract that defines what a class must do, but not how
   it should do it.

   Imagine you're building QueueLess, and you need an authentication service.

   Your authentication service should support three operations:
     1. Register a new user.
     2. Log in an existing user.
     3. Retrieve the currently logged-in user's details.

   We know these operations are required, but we haven't implemented their
   logic yet.

   An interface allows us to define these requirements first.

   For example:
       public interface IAuthService
       {
           Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);
           Task<AuthResponseDto> LoginAsync(LoginUserDto dto);
           Task<UserResponseDto?> GetCurrentUserAsync(int userId);
       }

   Think of it like a job description:
     - The interface says what responsibilities the service has.
     - The class that implements the interface must fulfil those
       responsibilities.

   Important: An interface does not contain the actual registration, login,
   or authentication logic. That logic belongs in AuthService.cs.

--------------------------------------------------------------------------------

2. Why should we use interfaces?

   You might wonder: Why can't we directly create an AuthService class and put
   all the methods inside it?

   We actually can! But interfaces give us important advantages.

   Reason 1: Loose coupling
   ------------------------------------------------------------
   Let's imagine that we directly inject AuthService into our AuthController.

   Without an interface:
       public class AuthController : ControllerBase
       {
           private readonly AuthService _authService;

           public AuthController(AuthService authService)
           {
               _authService = authService;
           }
       }

   Here, AuthController directly depends on the concrete AuthService class.
   This means the controller is tightly connected to that particular
   implementation.

   Now imagine that later we want to replace our authentication
   implementation with another one. We may need to change how the controller
   receives its dependency.

   With an interface:
       public class AuthController : ControllerBase
       {
           private readonly IAuthService _authService;

           public AuthController(IAuthService authService)
           {
               _authService = authService;
           }
       }

   Notice the difference: AuthService becomes IAuthService.
   Now the controller depends on the interface rather than a specific
   implementation. We can provide any class that implements IAuthService.

   Without an interface        With an interface
   AuthController                AuthController
   Direct dependency             Depends on abstraction
   AuthService                   IAuthService
                                       |
                               Implemented by
                                       |
                                    AuthService

   This concept is called loose coupling. It makes our application easier to
   maintain and modify.

   Reason 2: Easier testing
   ------------------------------------------------------------
   Imagine you want to test your AuthController.

   You don't necessarily want to connect to the actual database or execute
   real authentication logic every time you run a test.

   Instead, you can create a fake implementation of IAuthService:

       public class FakeAuthService : IAuthService
       {
           public Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
           {
               // Return fake registration result
           }

           public Task<AuthResponseDto> LoginAsync(LoginUserDto dto)
           {
               // Return fake login result
           }

           public Task<UserResponseDto?> GetCurrentUserAsync(int userId)
           {
               // Return fake user result
           }
       }

   You can use this fake service when testing your controller. This means you
   can test your controller independently without depending on the real
   authentication implementation. This is particularly useful when writing
   unit tests.

   Reason 3: Maintainable and scalable code
   ------------------------------------------------------------
   Imagine QueueLess becomes bigger.

   Later, you might have:
     - AuthService        – handles authentication.
     - UserService        – handles user management.
     - QueueService       – handles queue operations.
     - AppointmentService – handles appointments.

   Each service can have its own interface. This gives each service a clearly
   defined contract and makes the application easier to organize.

--------------------------------------------------------------------------------

3. Understanding the interface syntax
--------------------------------------------------------------------------------

A. public interface IAuthService
   ------------------------------------------------------------
   public interface IAuthService

   There are three important parts:
       Syntax         Meaning
       ------         -------
       public         Makes the interface accessible from other classes and
                      parts of the application.
       interface      Tells C# that we are declaring an interface.
       IAuthService   The name of our interface.

   Why does the name start with I?
   In C#, the common naming convention is to start interface names with an
   uppercase I.

   Examples:
       IAuthService
       IUserService
       IEmailService
       IRepository

   It helps developers immediately identify that something is an interface
   rather than a regular class.

B. Understanding Task
   ------------------------------------------------------------
   Look at this method:
       Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);

   What is Task?
   In C#, Task represents an asynchronous operation that may complete in the
   future.

   For example, when registering a user, we might need to:
     1. Receive the registration information.
     2. Check whether the email already exists in the database.
     3. Hash the password.
     4. Save the user to the database.
     5. Return the user's information.

   Database operations take time. Instead of blocking the application while
   waiting for the database, we can use asynchronous programming. That's why
   we use Task.

   There are two common forms:
       Task                        Represents an asynchronous operation that
                                   does not return a result.
       Task<UserResponseDto>       Represents an asynchronous operation that
                                   eventually returns a UserResponseDto.

   Think of it this way:
       Task                        Operation completes without returning a value.
       Task<UserResponseDto>       Operation completes and returns a
                                   UserResponseDto.

   You will normally see these methods implemented using async and await:

       public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
       {
           // Registration logic goes here
       }

   Notice that the implementation has async, but the interface declaration
   does not. That's because the interface only describes the method's
   signature. It doesn't need to specify whether the implementation uses the
   async keyword internally.

C. Understanding UserResponseDto
   ------------------------------------------------------------
   Task<UserResponseDto>

   UserResponseDto is the type of data that the method returns after
   completing its asynchronous operation.

   For example, after successful registration, we might return:
       {
           "id": 1,
           "fullName": "Amie",
           "email": "amie@example.com",
           "role": "Customer"
       }

   We use a response DTO to control which information is returned to the
   client. For example, we should never return the user's password hash in
   the registration response.

D. Understanding RegisterUserDto dto
   ------------------------------------------------------------
   RegisterAsync(RegisterUserDto dto);

   Part            Meaning
   ----            -------
   RegisterUserDto The data type of the parameter.
   dto             The parameter name.

   The controller will receive registration data from the client and pass it
   to the service.

   For example, the client might send:
       {
           "fullName": "Amie",
           "email": "amie@example.com",
           "password": "Password123"
       }

   ASP.NET Core converts the incoming JSON into a RegisterUserDto object. The
   service receives that object through the dto parameter.

   Why use a DTO instead of passing individual values?
   Because it allows us to group related request information into one object.

E. Understanding the semicolon ;
   ------------------------------------------------------------
   Look at:
       Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);

   Notice there is no method body. We don't use curly braces { } because we
   are only declaring the method, not implementing it.

   The semicolon indicates the end of the method declaration. The actual
   implementation will be in AuthService.cs.

--------------------------------------------------------------------------------

4. Understanding the ? in UserResponseDto?
   ------------------------------------------------------------
   Task<UserResponseDto?> GetCurrentUserAsync(int userId);

   What does ? mean here?
   It indicates that the method may return either:
     - A UserResponseDto object if the user exists.
     - null if the user cannot be found.

   For example: Imagine the user with ID 15 doesn't exist. Instead of
   returning an empty user object, we can return null. This is useful because
   we can handle that situation in our controller and return an appropriate
   HTTP response, such as 404 Not Found.

   Compare:
       Task<UserResponseDto>       A non-null result is expected.
       Task<UserResponseDto?>      A result or null is possible.

   This syntax is part of C# nullable reference types.

--------------------------------------------------------------------------------

5. Understanding the three methods in QueueLess
   ------------------------------------------------------------
   Method                 Input              Expected output   Responsibility
   ------                 -----              ----------------  --------------
   RegisterAsync()        RegisterUserDto    UserResponseDto   Register a new user.
   LoginAsync()           LoginUserDto       AuthResponseDto   Authenticate a user and
                                                             return authentication info.
   GetCurrentUserAsync()  int userId         UserResponseDto?  Retrieve user details using
                                                             their ID.

   A little more about each:

   1. RegisterAsync()
      - Receive registration details.
      - Check whether the email already exists.
      - Hash the password.
      - Assign the appropriate default role.
      - Save the user.
      - Return the user information.

   2. LoginAsync()
      - Find the user using their email.
      - Verify the password.
      - Generate an authentication token (JWT).
      - Return the token and relevant user information.

   3. GetCurrentUserAsync()
      - Receive the user ID.
      - Find the corresponding user in the database.
      - Return the user information if found.
      - Return null if the user doesn't exist.

--------------------------------------------------------------------------------

6. How everything connects in QueueLess
   ------------------------------------------------------------
   Client / Frontend        Sends HTTP requests
                            |
                            v
   AuthController           Receives requests and calls service methods
                            |
                            v
   IAuthService             Interface / Contract
                            Defines which methods must be available
                            |
                            v
   AuthService              Contains actual registration and login logic
                            |
                            v
   Database                 Stores and retrieves user information

   One additional thing: ASP.NET Core uses Dependency Injection (DI) to
   connect IAuthService with AuthService.

   We will register that relationship in Program.cs:
       builder.Services.AddScoped<IAuthService, AuthService>();

   This tells ASP.NET Core:
       "When something requests IAuthService, provide an instance of AuthService."

   We'll cover this when we reach dependency injection.

--------------------------------------------------------------------------------

7. What you should remember
   ------------------------------------------------------------
   Concept                Remember
   -------                -------
   Interface              Defines a contract.
   public                 Accessible outside the declaring type.
   interface              Declares an interface.
   IAuthService           Interface naming convention (starts with I).
   Task                   Represents an asynchronous operation.
   Task<T>                Asynchronous operation that returns a value of type T.
   <?>                      Indicates that null is possible.
   DTO                    Transfers data between application layers.
   ;                      Ends a method declaration without a body.
   Loose coupling         Classes depend on abstractions instead of specific
                          implementations.

--------------------------------------------------------------------------------

Check your understanding
   Before moving to AuthService.cs, try answering these three questions.
================================================================================
*/

public interface IAuthService
{
    Task<UserRegisterResponseDTO> RegisterAsync(UserRegisterDTO dto);

    Task<LoginResponseDto> LoginAsync(LoginUserDto dto);

    Task<UserRegisterResponseDTO?> GetCurrentUserAsync(int userId);
}
