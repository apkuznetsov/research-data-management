package ddss.common.dto;

import lombok.Getter;
import lombok.Setter;

/** Wire response carrying a human-readable feedback message. */
@Getter
@Setter
public class Feedback {

    private String message;

    public Feedback() {
    }

    public Feedback(String message) {
        this.message = message;
    }
}
