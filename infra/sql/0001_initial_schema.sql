CREATE EXTENSION IF NOT EXISTS postgis;
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE EXTENSION IF NOT EXISTS pgcrypto;
    CREATE EXTENSION IF NOT EXISTS postgis;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE attachments (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        report_id uuid,
        message_id uuid,
        uploaded_by_user_id uuid NOT NULL,
        storage_key uuid NOT NULL,
        original_filename character varying(255) NOT NULL,
        mime_type character varying(128) NOT NULL,
        size_bytes bigint NOT NULL,
        sha256 character varying(64) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_attachments PRIMARY KEY (id),
        CONSTRAINT ck_attachments_size_positive CHECK (size_bytes > 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE audit_logs (
        id uuid NOT NULL,
        occurred_at timestamp with time zone NOT NULL,
        actor_user_id uuid,
        exercise_id uuid,
        action character varying(100) NOT NULL,
        resource_type character varying(64) NOT NULL,
        resource_id character varying(128),
        ip_address character varying(64),
        request_id character varying(128),
        before_json jsonb,
        after_json jsonb,
        outcome character varying(32) NOT NULL,
        CONSTRAINT pk_audit_logs PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE event_templates (
        id uuid NOT NULL,
        code character varying(64) NOT NULL,
        category character varying(64) NOT NULL,
        title character varying(255) NOT NULL,
        description text,
        severity character varying(32) NOT NULL,
        default_sla_minutes integer NOT NULL,
        default_payload_json jsonb NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_event_templates PRIMARY KEY (id),
        CONSTRAINT ck_event_templates_sla_positive CHECK (default_sla_minutes > 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE organizations (
        id uuid NOT NULL,
        parent_id uuid,
        code character varying(64) NOT NULL,
        name character varying(200) NOT NULL,
        echelon character varying(64) NOT NULL,
        org_type character varying(64) NOT NULL,
        side character varying(32) NOT NULL,
        color_hex character varying(16) NOT NULL,
        symbol_code character varying(64),
        description text,
        classification_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        deleted_at timestamp with time zone,
        CONSTRAINT pk_organizations PRIMARY KEY (id),
        CONSTRAINT ck_organizations_no_self_parent CHECK (parent_id IS NULL OR parent_id <> id),
        CONSTRAINT fk_organizations_organizations_parent_id FOREIGN KEY (parent_id) REFERENCES organizations (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE permissions (
        id uuid NOT NULL,
        code character varying(100) NOT NULL,
        resource character varying(64) NOT NULL,
        action character varying(64) NOT NULL,
        description text,
        CONSTRAINT pk_permissions PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE roles (
        id uuid NOT NULL,
        code character varying(64) NOT NULL,
        name character varying(128) NOT NULL,
        scope character varying(32) NOT NULL,
        description text,
        CONSTRAINT pk_roles PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE scenarios (
        id uuid NOT NULL,
        code character varying(64) NOT NULL,
        title character varying(255) NOT NULL,
        summary text,
        pedagogical_objectives text,
        target_duration_minutes integer NOT NULL,
        tags_json jsonb NOT NULL,
        is_archived boolean NOT NULL,
        created_by_user_id uuid NOT NULL,
        classification_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        deleted_at timestamp with time zone,
        CONSTRAINT pk_scenarios PRIMARY KEY (id),
        CONSTRAINT ck_scenarios_duration_positive CHECK (target_duration_minutes > 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE system_settings (
        key character varying(100) NOT NULL,
        value_json jsonb NOT NULL,
        updated_by_user_id uuid,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_system_settings PRIMARY KEY (key)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE users (
        id uuid NOT NULL,
        email character varying(255) NOT NULL,
        username character varying(100) NOT NULL,
        password_hash character varying(512) NOT NULL,
        full_name character varying(200) NOT NULL,
        is_active boolean NOT NULL,
        failed_login_attempts integer NOT NULL,
        locked_until timestamp with time zone,
        clearance_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_users PRIMARY KEY (id),
        CONSTRAINT ck_users_failed_attempts_non_negative CHECK (failed_login_attempts >= 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE role_permissions (
        role_id uuid NOT NULL,
        permission_id uuid NOT NULL,
        CONSTRAINT pk_role_permissions PRIMARY KEY (role_id, permission_id),
        CONSTRAINT fk_role_permissions_permissions_permission_id FOREIGN KEY (permission_id) REFERENCES permissions (id) ON DELETE CASCADE,
        CONSTRAINT fk_role_permissions_roles_role_id FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE scenario_versions (
        id uuid NOT NULL,
        scenario_id uuid NOT NULL,
        version_number character varying(32) NOT NULL,
        is_frozen boolean NOT NULL,
        initial_sim_time timestamp with time zone NOT NULL,
        default_bounds geometry(Polygon, 4326),
        config_json jsonb NOT NULL,
        classification_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_scenario_versions PRIMARY KEY (id),
        CONSTRAINT fk_scenario_versions_scenarios_scenario_id FOREIGN KEY (scenario_id) REFERENCES scenarios (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE organization_members (
        organization_id uuid NOT NULL,
        user_id uuid NOT NULL,
        position_title character varying(128),
        is_primary boolean NOT NULL,
        joined_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_organization_members PRIMARY KEY (organization_id, user_id),
        CONSTRAINT fk_organization_members_organizations_organization_id FOREIGN KEY (organization_id) REFERENCES organizations (id) ON DELETE CASCADE,
        CONSTRAINT fk_organization_members_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE user_roles (
        user_id uuid NOT NULL,
        role_id uuid NOT NULL,
        assigned_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_user_roles PRIMARY KEY (user_id, role_id),
        CONSTRAINT fk_user_roles_roles_role_id FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE RESTRICT,
        CONSTRAINT fk_user_roles_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE user_sessions (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        refresh_token_hash character varying(128) NOT NULL,
        token_family_id uuid NOT NULL,
        ip_address character varying(64),
        user_agent character varying(512),
        created_at timestamp with time zone NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        revoked_at timestamp with time zone,
        replaced_by_session_id uuid,
        CONSTRAINT pk_user_sessions PRIMARY KEY (id),
        CONSTRAINT fk_user_sessions_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE exercises (
        id uuid NOT NULL,
        scenario_version_id uuid NOT NULL,
        code character varying(64) NOT NULL,
        title character varying(255) NOT NULL,
        status character varying(32) NOT NULL,
        random_seed bigint NOT NULL,
        sim_time timestamp with time zone NOT NULL,
        clock_speed double precision NOT NULL,
        last_event_seq bigint NOT NULL,
        visibility_policy_json jsonb NOT NULL,
        classification_level integer NOT NULL,
        version_lock integer NOT NULL,
        started_at timestamp with time zone,
        ended_at timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_exercises PRIMARY KEY (id),
        CONSTRAINT ck_exercises_clock_speed_range CHECK (clock_speed >= 0.5 AND clock_speed <= 10.0),
        CONSTRAINT fk_exercises_scenario_versions_scenario_version_id FOREIGN KEY (scenario_version_id) REFERENCES scenario_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE channels (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        name character varying(150) NOT NULL,
        channel_type character varying(32) NOT NULL,
        organization_id uuid,
        secondary_organization_id uuid,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_channels PRIMARY KEY (id),
        CONSTRAINT fk_channels_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE decisions (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        organization_id uuid,
        author_user_id uuid NOT NULL,
        validator_user_id uuid,
        decision_type character varying(64) NOT NULL,
        title character varying(255) NOT NULL,
        status character varying(32) NOT NULL,
        context_text text NOT NULL,
        options_json jsonb NOT NULL,
        selected_option text,
        resource_impact_json jsonb NOT NULL,
        related_event_id uuid,
        related_report_id uuid,
        validator_comment text,
        validated_at timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_decisions PRIMARY KEY (id),
        CONSTRAINT fk_decisions_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE entities (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        organization_id uuid NOT NULL,
        code character varying(64) NOT NULL,
        name character varying(200) NOT NULL,
        entity_type character varying(64) NOT NULL,
        status character varying(32) NOT NULL,
        geom geometry(Geometry, 4326),
        altitude_meters double precision NOT NULL,
        heading_deg double precision NOT NULL,
        speed_kmh double precision NOT NULL,
        attributes_json jsonb NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_entities PRIMARY KEY (id),
        CONSTRAINT ck_entities_speed_non_negative CHECK (speed_kmh >= 0),
        CONSTRAINT fk_entities_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE,
        CONSTRAINT fk_entities_organizations_organization_id FOREIGN KEY (organization_id) REFERENCES organizations (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE evaluation_metrics (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        metric_code character varying(64) NOT NULL,
        formula_version character varying(32) NOT NULL,
        value_numeric double precision NOT NULL,
        unit character varying(32) NOT NULL,
        weight double precision NOT NULL,
        details_json jsonb NOT NULL,
        computed_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_evaluation_metrics PRIMARY KEY (id),
        CONSTRAINT ck_evaluation_metrics_weight_non_negative CHECK (weight >= 0),
        CONSTRAINT fk_evaluation_metrics_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE evaluations (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        evaluator_user_id uuid NOT NULL,
        qualitative_rubric_json jsonb NOT NULL,
        instructor_notes text,
        finalized_at timestamp with time zone,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_evaluations PRIMARY KEY (id),
        CONSTRAINT fk_evaluations_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE events (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        template_id uuid,
        code character varying(64) NOT NULL,
        category character varying(64) NOT NULL,
        title character varying(255) NOT NULL,
        description text,
        severity character varying(32) NOT NULL,
        trigger_type character varying(32) NOT NULL,
        scheduled_sim_time timestamp with time zone,
        triggered_sim_time timestamp with time zone,
        status character varying(32) NOT NULL,
        sla_minutes integer NOT NULL,
        payload_json jsonb NOT NULL,
        created_by_user_id uuid NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_events PRIMARY KEY (id),
        CONSTRAINT ck_events_sla_positive CHECK (sla_minutes > 0),
        CONSTRAINT fk_events_event_templates_template_id FOREIGN KEY (template_id) REFERENCES event_templates (id) ON DELETE SET NULL,
        CONSTRAINT fk_events_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE map_layers (
        id uuid NOT NULL,
        scenario_version_id uuid,
        exercise_id uuid,
        name character varying(200) NOT NULL,
        layer_type character varying(64) NOT NULL,
        source_type character varying(64) NOT NULL,
        geo_json_data jsonb NOT NULL,
        bbox geometry(Polygon, 4326),
        style_json jsonb NOT NULL,
        z_index integer NOT NULL,
        is_visible_by_default boolean NOT NULL,
        attribution character varying(512) NOT NULL,
        license_code character varying(64) NOT NULL,
        classification_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_map_layers PRIMARY KEY (id),
        CONSTRAINT fk_map_layers_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE,
        CONSTRAINT fk_map_layers_scenario_versions_scenario_version_id FOREIGN KEY (scenario_version_id) REFERENCES scenario_versions (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE participants (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        user_id uuid NOT NULL,
        organization_id uuid,
        is_active boolean NOT NULL,
        joined_at timestamp with time zone NOT NULL,
        last_seen_at timestamp with time zone,
        CONSTRAINT pk_participants PRIMARY KEY (id),
        CONSTRAINT fk_participants_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE,
        CONSTRAINT fk_participants_organizations_organization_id FOREIGN KEY (organization_id) REFERENCES organizations (id) ON DELETE RESTRICT,
        CONSTRAINT fk_participants_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE reports (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        author_user_id uuid NOT NULL,
        organization_id uuid,
        report_type character varying(32) NOT NULL,
        title character varying(255) NOT NULL,
        structured_data_json jsonb NOT NULL,
        completeness_score double precision NOT NULL,
        status character varying(32) NOT NULL,
        related_event_id uuid,
        submitted_sim_time timestamp with time zone,
        acknowledged_at timestamp with time zone,
        classification_level integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_reports PRIMARY KEY (id),
        CONSTRAINT ck_reports_completeness_bounds CHECK (completeness_score >= 0 AND completeness_score <= 100),
        CONSTRAINT fk_reports_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE simulation_logs (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        event_seq bigint NOT NULL,
        sim_time timestamp with time zone NOT NULL,
        server_ts timestamp with time zone NOT NULL,
        event_type character varying(64) NOT NULL,
        actor_user_id uuid,
        payload_json jsonb NOT NULL,
        CONSTRAINT pk_simulation_logs PRIMARY KEY (id),
        CONSTRAINT fk_simulation_logs_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE simulation_snapshots (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        event_seq bigint NOT NULL,
        sim_time timestamp with time zone NOT NULL,
        state_blob_json jsonb NOT NULL,
        checksum_sha256 character varying(64) NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_simulation_snapshots PRIMARY KEY (id),
        CONSTRAINT fk_simulation_snapshots_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE messages (
        id uuid NOT NULL,
        channel_id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        sender_user_id uuid NOT NULL,
        client_msg_id uuid NOT NULL,
        priority character varying(32) NOT NULL,
        body text NOT NULL,
        sim_time timestamp with time zone NOT NULL,
        created_at timestamp with time zone NOT NULL,
        reply_to_message_id uuid,
        search_vector tsvector GENERATED ALWAYS AS (to_tsvector('french', coalesce(body, ''))) STORED,
        CONSTRAINT pk_messages PRIMARY KEY (id),
        CONSTRAINT fk_messages_channels_channel_id FOREIGN KEY (channel_id) REFERENCES channels (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE tasks (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        decision_id uuid,
        organization_id uuid,
        assignee_user_id uuid,
        title character varying(255) NOT NULL,
        objective text,
        category character varying(32) NOT NULL,
        priority character varying(32) NOT NULL,
        status character varying(32) NOT NULL,
        due_sim_time timestamp with time zone,
        status_reason text,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_tasks PRIMARY KEY (id),
        CONSTRAINT fk_tasks_decisions_decision_id FOREIGN KEY (decision_id) REFERENCES decisions (id) ON DELETE SET NULL,
        CONSTRAINT fk_tasks_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE resources (
        id uuid NOT NULL,
        exercise_id uuid NOT NULL,
        organization_id uuid NOT NULL,
        entity_id uuid,
        code character varying(64) NOT NULL,
        name character varying(200) NOT NULL,
        category character varying(64) NOT NULL,
        unit character varying(32) NOT NULL,
        quantity_total double precision NOT NULL,
        quantity_available double precision NOT NULL,
        alert_threshold double precision NOT NULL,
        replenishment_delay_minutes integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        updated_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_resources PRIMARY KEY (id),
        CONSTRAINT ck_resources_available_bounds CHECK (quantity_available >= 0 AND quantity_available <= quantity_total),
        CONSTRAINT ck_resources_threshold_non_negative CHECK (alert_threshold >= 0),
        CONSTRAINT ck_resources_total_non_negative CHECK (quantity_total >= 0),
        CONSTRAINT fk_resources_entities_entity_id FOREIGN KEY (entity_id) REFERENCES entities (id) ON DELETE SET NULL,
        CONSTRAINT fk_resources_exercises_exercise_id FOREIGN KEY (exercise_id) REFERENCES exercises (id) ON DELETE CASCADE,
        CONSTRAINT fk_resources_organizations_organization_id FOREIGN KEY (organization_id) REFERENCES organizations (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE event_recipients (
        id uuid NOT NULL,
        event_id uuid NOT NULL,
        target_type character varying(32) NOT NULL,
        organization_id uuid,
        user_id uuid,
        acknowledged_at timestamp with time zone,
        acknowledged_sim_time timestamp with time zone,
        closed_at timestamp with time zone,
        response_text text,
        CONSTRAINT pk_event_recipients PRIMARY KEY (id),
        CONSTRAINT fk_event_recipients_events_event_id FOREIGN KEY (event_id) REFERENCES events (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE exercise_roles (
        participant_id uuid NOT NULL,
        role_id uuid NOT NULL,
        CONSTRAINT pk_exercise_roles PRIMARY KEY (participant_id, role_id),
        CONSTRAINT fk_exercise_roles_participants_participant_id FOREIGN KEY (participant_id) REFERENCES participants (id) ON DELETE CASCADE,
        CONSTRAINT fk_exercise_roles_roles_role_id FOREIGN KEY (role_id) REFERENCES roles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE task_comments (
        id uuid NOT NULL,
        task_id uuid NOT NULL,
        author_user_id uuid NOT NULL,
        body text NOT NULL,
        sim_time timestamp with time zone NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_task_comments PRIMARY KEY (id),
        CONSTRAINT fk_task_comments_tasks_task_id FOREIGN KEY (task_id) REFERENCES tasks (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE TABLE task_dependencies (
        task_id uuid NOT NULL,
        depends_on_task_id uuid NOT NULL,
        CONSTRAINT pk_task_dependencies PRIMARY KEY (task_id, depends_on_task_id),
        CONSTRAINT ck_task_dependencies_no_self_loop CHECK (task_id <> depends_on_task_id),
        CONSTRAINT fk_task_dependencies_tasks_depends_on_task_id FOREIGN KEY (depends_on_task_id) REFERENCES tasks (id) ON DELETE CASCADE,
        CONSTRAINT fk_task_dependencies_tasks_task_id FOREIGN KEY (task_id) REFERENCES tasks (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_attachments_exercise_id ON attachments (exercise_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_attachments_storage_key ON attachments (storage_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_audit_logs_actor_user_id_occurred_at ON audit_logs (actor_user_id, occurred_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_audit_logs_exercise_id_occurred_at ON audit_logs (exercise_id, occurred_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_audit_logs_occurred_at ON audit_logs (occurred_at DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_audit_logs_request_id ON audit_logs (request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_channels_exercise_id_channel_type_organization_id ON channels (exercise_id, channel_type, organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_decisions_exercise_id_status ON decisions (exercise_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_entities_attributes_json ON entities USING gin (attributes_json);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_entities_exercise_id_code ON entities (exercise_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_entities_exercise_id_organization_id ON entities (exercise_id, organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_entities_exercise_id_status ON entities (exercise_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_entities_geom ON entities USING gist (geom);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_entities_organization_id ON entities (organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_evaluation_metrics_exercise_id_metric_code ON evaluation_metrics (exercise_id, metric_code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_evaluations_exercise_id_evaluator_user_id ON evaluations (exercise_id, evaluator_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_event_recipients_event_id_organization_id_user_id ON event_recipients (event_id, organization_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_event_templates_code ON event_templates (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_events_exercise_id_code ON events (exercise_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_events_exercise_id_status_scheduled_sim_time ON events (exercise_id, status, scheduled_sim_time);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_events_template_id ON events (template_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_exercise_roles_role_id ON exercise_roles (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_exercises_code ON exercises (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_exercises_scenario_version_id ON exercises (scenario_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_exercises_status ON exercises (status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_map_layers_bbox ON map_layers USING gist (bbox);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_map_layers_exercise_id ON map_layers (exercise_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_map_layers_scenario_version_id ON map_layers (scenario_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_messages_channel_id_created_at ON messages (channel_id, created_at DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_messages_client_msg_id ON messages (client_msg_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_messages_exercise_id ON messages (exercise_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_messages_search_vector ON messages USING gin (search_vector);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_organization_members_user_id ON organization_members (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_organizations_code ON organizations (code) WHERE deleted_at IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_organizations_parent_id ON organizations (parent_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_participants_exercise_id_organization_id ON participants (exercise_id, organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_participants_exercise_id_user_id ON participants (exercise_id, user_id) WHERE is_active = true;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_participants_organization_id ON participants (organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_participants_user_id ON participants (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_permissions_code ON permissions (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_reports_exercise_id_report_type_status ON reports (exercise_id, report_type, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_reports_structured_data_json ON reports USING gin (structured_data_json);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_resources_entity_id ON resources (entity_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_resources_exercise_id_code ON resources (exercise_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_resources_exercise_id_organization_id ON resources (exercise_id, organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_resources_organization_id ON resources (organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_role_permissions_permission_id ON role_permissions (permission_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_roles_scope_code ON roles (scope, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_scenario_versions_default_bounds ON scenario_versions USING gist (default_bounds);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_scenario_versions_scenario_id_version_number ON scenario_versions (scenario_id, version_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_scenarios_code ON scenarios (code) WHERE deleted_at IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_simulation_logs_exercise_id_event_seq ON simulation_logs (exercise_id, event_seq);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_simulation_logs_exercise_id_sim_time ON simulation_logs (exercise_id, sim_time);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_simulation_snapshots_exercise_id_event_seq ON simulation_snapshots (exercise_id, event_seq);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_task_comments_task_id_created_at ON task_comments (task_id, created_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_task_dependencies_depends_on_task_id ON task_dependencies (depends_on_task_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_tasks_decision_id ON tasks (decision_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_tasks_exercise_id_organization_id ON tasks (exercise_id, organization_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_tasks_exercise_id_status ON tasks (exercise_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_user_roles_role_id ON user_roles (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_user_sessions_refresh_token_hash ON user_sessions (refresh_token_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_user_sessions_token_family_id ON user_sessions (token_family_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE INDEX ix_user_sessions_user_id_revoked_at ON user_sessions (user_id, revoked_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_email ON users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_username ON users (username);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261129075442_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261129075442_InitialCreate', '8.0.11');
    END IF;
END $EF$;
COMMIT;

