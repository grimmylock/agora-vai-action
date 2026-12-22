# Mind Weaver puppets: superseded (2026-12-10)

Yan changed the move the same day: the Coil Hall is littered with 8 dead husks, and the Weaver strings them up from the ceiling (threads flung up from her hands, falling onto the bodies) and works them as puppets; a cut string drops a husk back to a body she can raise again. Bodies cannot be destroyed. Built in `WeaverBoss.cs` ("the puppets" block).

No husk-arrival effect is needed any more: the bodies are already lying in the hall, and the strings and the stand-up are drawn by the game. If the stand-up looks too sudden in Unity, the one effect worth making later is a small jolt where the string catches the body (a violet spark and a puff of floor dust, ~0.4 s, no body in it).
