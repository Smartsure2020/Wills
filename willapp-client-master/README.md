# Elevate Web

## Docker
### Build
```shell
docker build -t jrfmdev/elevate-web:prod .
```
***P.S.*** Avoid using `--no-cache` as we dynamically build and update an OS to incorporate both Node and DotNet 8  

1st build or no cache builds will take quite long.

#### Locally Published Code
If you locally published code instead of letting the docker image do it then you can use the alternative Dockerfile
```shell
docker build -f ./DockerfilePrePublished  -t jrfmdev/elevate-web:prod .
```
This will copy the locally published release files into the NGINX container


### Push
```shell
docker push jrfmdev/elevate-web:prod
```

### Verify
You can run the container locally on localhost to verify all styles etc are pulling through correctly
```shell
docker run -it --rm --name elevate-web -p 7237:80 jrfmdev/elevate-web:prod
```

Then simply open the browser on `http://localhost:7237`

### Debug Build
```shell
docker build -t jrfmdev/elevate-web:prod . --no-cache --progress=plain
```
