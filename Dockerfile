# Use .NET SDK image for development environment
FROM mcr.microsoft.com/dotnet/sdk:9.0

# Install dependencies for Avalonia UI (X11 libraries)
RUN apt-get update && \
    apt-get install -y \
    libx11-6 \
    libice6 \
    libsm6 \
    libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*

# Set working directory
WORKDIR /app

# Copy project files
COPY . .

# Restore NuGet packages during build
RUN dotnet restore

# Default to bash shell
CMD ["/bin/bash"]