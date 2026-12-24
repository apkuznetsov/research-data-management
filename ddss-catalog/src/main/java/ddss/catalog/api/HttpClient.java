package ddss.catalog.api;

import org.springframework.web.client.RestTemplate;

/** Shared HTTP client for catalog-to-storage calls; auth headers come from ddss-common. */
public class HttpClient {

    public static RestTemplate client = new RestTemplate();
}
