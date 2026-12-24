# syntax=docker/dockerfile:1
#
# Multi-stage build for DDSS Storage. Build context is the repository root
# (docker-compose sets build.context: ../..), so paths here are relative to it.
# The runnable jar is produced inside the image — nothing must be pre-copied.

FROM maven:3.9-eclipse-temurin-17 AS build
WORKDIR /workspace
COPY ddss-common ./ddss-common
COPY ddss-storage ./ddss-storage
RUN mvn -B -f ddss-common/pom.xml -DskipTests install \
    && mvn -B -f ddss-storage/pom.xml -DskipTests package

FROM eclipse-temurin:17-jre
WORKDIR /app
RUN useradd --system --uid 1001 --create-home ddss
COPY --from=build /workspace/ddss-storage/target/ddss-storage-0.0.1.jar app.jar
USER ddss
EXPOSE 8081
ENTRYPOINT ["java", "-jar", "app.jar"]
