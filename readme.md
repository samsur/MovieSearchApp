# Movie Search App

A simple Blazor WebAssembly application for searching movies using the OMDb API. Users can search for movies by title and view detailed information about each movie.

## What This Project Includes

### Pages
- **Movies.razor** - Main search page with search functionality and results display
- **MovieDetails.razor** - Detailed view page showing comprehensive movie information

### Services
- **MovieService.cs** - Service layer handling all API communication with OMDb
- **IMovieService** - Interface for movie service operations

### Models
- **Movie.cs** - Model for basic movie search results
- **MovieDetail.cs** - Model for detailed movie information
- **MovieSearchResponse.cs** - Model for API search response

### Features
- Search movies by title
- Display search results in a responsive grid layout
- View detailed movie information including:
  - Plot summary
  - Cast and crew
  - Release date and runtime
  - Genre and ratings
  - Awards and nominations
  - Movie poster
- Direct links to IMDb
- Loading states and error handling
- Responsive design using Bootstrap 5

## Prerequisites

- .NET 9.0 SDK or later
- A valid OMDb API key (get one free at http://www.omdbapi.com/apikey.aspx)

## Getting Started

### 1. Clone the Repository

Clone the project to your local machine:

```bash
git clone https://github.com/samsur/MovieSearchApp.git
cd MovieSearchApp
```

### 2. Configure API Key

Open the `wwwroot/appsettings.json` file and update your OMDb API key:

```json
{
  "OmdbApi": {
    "ApiKey": "your-api-key-here",
    "BaseUrl": "http://www.omdbapi.com/"
  }
}
```

### 3. Restore Dependencies

Open a terminal in the project directory and run:

```bash
dotnet restore
```

### 4. Run the Application

Start the development server:

```bash
dotnet run
```

Or use:

```bash
dotnet watch
```

This will start the application and automatically open it in your default browser. The app will  on  `http://localhost:5000`.

### 5. Use the Application

1. Navigate to the search page (default route `/search`)
2. Enter a movie title in the search box
3. Click the "Search" button
4. Browse the results and click on any movie to view detailed information
5. Click "Back to Search" to return to the search page

## Project Structure

```
MovieSearchApp/
├── Models/                    
│   ├── Movie.cs
│   ├── MovieDetail.cs
│   └── MovieSearchResponse.cs
├── Pages/                     # Razor components/pages
│   ├── Movies.razor          # Search page
│   └── MovieDetails.razor    # Details page
├── Services/                  # Business logic
│   ├── IMovieService.cs
│   └── MovieService.cs
├── Layout/                    # Layout components
├── Properties/                # Project properties
├── wwwroot/                   # Static files
│   ├── appsettings.json      # Configuration
│   ├── index.html            # Main HTML file
│   └── css/                  # Stylesheets
├── App.razor                 # Root component
├── Program.cs                # Application entry point
├── _Imports.razor            # Global imports
└── MovieSearchApp.csproj     # Project file
```

## Technology Stack

- **Framework**: Blazor WebAssembly (.NET 9.0)
- **UI Framework**: Bootstrap 5
- **API**: OMDb (Open Movie Database)
- **HTTP Client**: System.Net.Http
- **Serialization**: System.Text.Json

## Notes

- The application runs entirely in the browser (WebAssembly)
- All API calls are made directly from the client
- Internet connection required for API access
- Free OMDb API key has a daily limit of 1,000 requests

