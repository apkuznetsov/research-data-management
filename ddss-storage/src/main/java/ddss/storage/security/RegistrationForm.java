package ddss.storage.security;

import ddss.storage.domain.CatalogUser;
import org.springframework.security.crypto.password.PasswordEncoder;

/** Storage-specific registration form: adds persistence mapping on top of the shared DTO. */
public class RegistrationForm extends ddss.common.security.RegistrationForm {

    public RegistrationForm() {
    }

    public RegistrationForm(String username, String password, String about,
                            String ipAddress, short port, boolean isStorage) {
        super(username, password, about, ipAddress, port, isStorage);
    }

    public CatalogUser toDeviceUser(PasswordEncoder passwordEncoder) {
        return new CatalogUser(
                getUsername(), passwordEncoder.encode(getPassword()), getAbout(),
                getIpAddress(), getPort(), isStorage());
    }
}
