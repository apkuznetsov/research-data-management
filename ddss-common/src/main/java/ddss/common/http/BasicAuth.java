package ddss.common.http;

import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;

import java.nio.charset.StandardCharsets;
import java.util.Base64;

/** HTTP Basic authorization header builder shared across DDSS services. */
public final class BasicAuth {

    private BasicAuth() {
    }

    public static HttpHeaders createHeaders(String username, String password) {
        String credentials = username + ":" + password;
        String encoded = Base64.getEncoder()
                .encodeToString(credentials.getBytes(StandardCharsets.UTF_8));
        HttpHeaders headers = new HttpHeaders();
        headers.setContentType(MediaType.APPLICATION_JSON);
        headers.add(HttpHeaders.AUTHORIZATION, "Basic " + encoded);
        return headers;
    }
}
