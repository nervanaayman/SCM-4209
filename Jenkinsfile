pipeline {
    agent any

    environment {
    KUBECONFIG = 'C:\\Users\\nerva\\.kube\\config'
}

    options {
        timestamps()
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Restore') {
            steps {
                bat 'dotnet restore SCM-4209.slnx'
            }
        }

        stage('Build') {
            steps {
                bat 'dotnet build SCM-4209.slnx --configuration Release --no-restore'
            }
        }

        stage('Test') {
            steps {
                bat 'dotnet test SCM4209.Tests/SCM4209.Tests.csproj --configuration Release'
            }
        }

        stage('Build Docker Images') {
            steps {
                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\docker.exe" build -t scm4209-creditsservice:v1 -f CreditsService/Dockerfile CreditsService'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\docker.exe" build -t scm4209-rentalservice:v1 -f RentalService/Dockerfile RentalService'
            }
        }

        stage('Deploy to Kubernetes') {
            steps {
                // Check Kubernetes connection
                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" config current-context'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" config view --minify -o jsonpath="{.clusters[0].cluster.server}"'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" get nodes'

                // Apply Kubernetes manifests
                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" apply -f Kubernetes/namespace.yaml'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" apply -f Kubernetes/credits-deployment.yaml'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" apply -f Kubernetes/credits-service.yaml'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" apply -f Kubernetes/rental-deployment.yaml'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" apply -f Kubernetes/rental-service.yaml'

                // Wait for deployments
                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" rollout status deployment/creditsservice -n scm-4209'

                bat '"C:\\Users\\nerva\\AppData\\Local\\Programs\\DockerDesktop\\resources\\bin\\kubectl.exe" rollout status deployment/rentalservice -n scm-4209'
            }
        }
    }

    post {
        success {
            echo 'SCM-4209 Pipeline completed successfully!'
        }

        failure {
            echo 'SCM-4209 Pipeline failed. Check Console Output.'
        }
    }
}
