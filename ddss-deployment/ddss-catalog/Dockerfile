# syntax=docker/dockerfile:1
#
# Multi-stage build for DDSS Catalog. Build context is the repository root
# (docker-compose sets build.context: ../..), so paths here are relative to it.
# The runnable jar is produced inside the image — nothing must be pre-copied.

FROM maven:3.9-eclipse-temurin-17 AS build
WORKDIR /workspace
COPY ddss-common ./ddss-common
COPY ddss-catalog ./ddss-catalog
# Module poms are self-contained (Boot parent from Central), no aggregator needed.
RUN mvn -B -f ddss-common/pom.xml -DskipTests install \
    && mvn -B -f ddss-catalog/pom.xml -DskipTests package

FROM eclipse-temurin:17-jre
WORKDIR /app
RUN useradd --system --uid 1001 --create-home ddss
COPY --from=build /workspace/ddss-catalog/target/ddss-catalog-0.0.1.jar app.jar
USER ddss
EXPOSE 8080
ENTRYPOINT ["java", "-jar", "app.jar"]
