1. Create a resource group
2. Create ACR
az acr create \
  --resource-group MyResourceGroup \
  --name myacrregistry \
  --sku Basic
3. docker build -t {serviceName}:{version}
4. az acr login --name MyACRRegistry
5. docker tag {serviceName}:{version}{ACRName}.azurecr.io/{serviceName}:{version}
6. docker push {ACRName}.azurecr.io/{serviceName}:{version}
7. az acr repository list --name MyACRRegistry --output table

Create cluster
az aks create \
    --resource-group MyResourceGroup \
    --name MyAKSCluster \
    --node-count 2 \
    --enable-addons monitoring \
    --generate-ssh-keys \
    --enable-managed-identity

az aks get-credentials --resource-group MyResourceGroup --name MyAKSCluster
kubectl get nodes

az aks update -n MyAKSCluster -g MyResourceGroup --attach-acr MyACRRegistry

Step 5: Create Kubernetes Deployment YAMLs

Step 6: Apply the YAMLs
kubectl apply -f rabbitmq-deployment.yaml
kubectl apply -f service2-deployment.yaml
kubectl apply -f service1-deployment.yaml

