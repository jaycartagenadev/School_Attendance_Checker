// coverage:ignore-file
// GENERATED CODE - DO NOT MODIFY BY HAND
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'students_state.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

T _$identity<T>(T value) => value;

final _privateConstructorUsedError = UnsupportedError(
  'It seems like you constructed your class using `MyClass._()`. This constructor is only meant to be used by freezed and you are not supposed to need it nor use it.\nPlease check the documentation here for more information: https://github.com/rrousselGit/freezed#adding-getters-and-methods-to-our-models',
);

/// @nodoc
mixin _$StudentsState {
  List<Student> get students => throw _privateConstructorUsedError;
  bool get isLoading => throw _privateConstructorUsedError;
  String? get error => throw _privateConstructorUsedError;
  int get currentPage => throw _privateConstructorUsedError;
  bool get hasMore => throw _privateConstructorUsedError;
  String? get searchQuery => throw _privateConstructorUsedError;

  /// Create a copy of StudentsState
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  $StudentsStateCopyWith<StudentsState> get copyWith =>
      throw _privateConstructorUsedError;
}

/// @nodoc
abstract class $StudentsStateCopyWith<$Res> {
  factory $StudentsStateCopyWith(
    StudentsState value,
    $Res Function(StudentsState) then,
  ) = _$StudentsStateCopyWithImpl<$Res, StudentsState>;
  @useResult
  $Res call({
    List<Student> students,
    bool isLoading,
    String? error,
    int currentPage,
    bool hasMore,
    String? searchQuery,
  });
}

/// @nodoc
class _$StudentsStateCopyWithImpl<$Res, $Val extends StudentsState>
    implements $StudentsStateCopyWith<$Res> {
  _$StudentsStateCopyWithImpl(this._value, this._then);

  // ignore: unused_field
  final $Val _value;
  // ignore: unused_field
  final $Res Function($Val) _then;

  /// Create a copy of StudentsState
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({
    Object? students = null,
    Object? isLoading = null,
    Object? error = freezed,
    Object? currentPage = null,
    Object? hasMore = null,
    Object? searchQuery = freezed,
  }) {
    return _then(
      _value.copyWith(
            students:
                null == students
                    ? _value.students
                    : students // ignore: cast_nullable_to_non_nullable
                        as List<Student>,
            isLoading:
                null == isLoading
                    ? _value.isLoading
                    : isLoading // ignore: cast_nullable_to_non_nullable
                        as bool,
            error:
                freezed == error
                    ? _value.error
                    : error // ignore: cast_nullable_to_non_nullable
                        as String?,
            currentPage:
                null == currentPage
                    ? _value.currentPage
                    : currentPage // ignore: cast_nullable_to_non_nullable
                        as int,
            hasMore:
                null == hasMore
                    ? _value.hasMore
                    : hasMore // ignore: cast_nullable_to_non_nullable
                        as bool,
            searchQuery:
                freezed == searchQuery
                    ? _value.searchQuery
                    : searchQuery // ignore: cast_nullable_to_non_nullable
                        as String?,
          )
          as $Val,
    );
  }
}

/// @nodoc
abstract class _$$StudentsStateImplCopyWith<$Res>
    implements $StudentsStateCopyWith<$Res> {
  factory _$$StudentsStateImplCopyWith(
    _$StudentsStateImpl value,
    $Res Function(_$StudentsStateImpl) then,
  ) = __$$StudentsStateImplCopyWithImpl<$Res>;
  @override
  @useResult
  $Res call({
    List<Student> students,
    bool isLoading,
    String? error,
    int currentPage,
    bool hasMore,
    String? searchQuery,
  });
}

/// @nodoc
class __$$StudentsStateImplCopyWithImpl<$Res>
    extends _$StudentsStateCopyWithImpl<$Res, _$StudentsStateImpl>
    implements _$$StudentsStateImplCopyWith<$Res> {
  __$$StudentsStateImplCopyWithImpl(
    _$StudentsStateImpl _value,
    $Res Function(_$StudentsStateImpl) _then,
  ) : super(_value, _then);

  /// Create a copy of StudentsState
  /// with the given fields replaced by the non-null parameter values.
  @pragma('vm:prefer-inline')
  @override
  $Res call({
    Object? students = null,
    Object? isLoading = null,
    Object? error = freezed,
    Object? currentPage = null,
    Object? hasMore = null,
    Object? searchQuery = freezed,
  }) {
    return _then(
      _$StudentsStateImpl(
        students:
            null == students
                ? _value._students
                : students // ignore: cast_nullable_to_non_nullable
                    as List<Student>,
        isLoading:
            null == isLoading
                ? _value.isLoading
                : isLoading // ignore: cast_nullable_to_non_nullable
                    as bool,
        error:
            freezed == error
                ? _value.error
                : error // ignore: cast_nullable_to_non_nullable
                    as String?,
        currentPage:
            null == currentPage
                ? _value.currentPage
                : currentPage // ignore: cast_nullable_to_non_nullable
                    as int,
        hasMore:
            null == hasMore
                ? _value.hasMore
                : hasMore // ignore: cast_nullable_to_non_nullable
                    as bool,
        searchQuery:
            freezed == searchQuery
                ? _value.searchQuery
                : searchQuery // ignore: cast_nullable_to_non_nullable
                    as String?,
      ),
    );
  }
}

/// @nodoc

class _$StudentsStateImpl implements _StudentsState {
  const _$StudentsStateImpl({
    final List<Student> students = const <Student>[],
    this.isLoading = false,
    this.error,
    this.currentPage = 1,
    this.hasMore = false,
    this.searchQuery,
  }) : _students = students;

  final List<Student> _students;
  @override
  @JsonKey()
  List<Student> get students {
    if (_students is EqualUnmodifiableListView) return _students;
    // ignore: implicit_dynamic_type
    return EqualUnmodifiableListView(_students);
  }

  @override
  @JsonKey()
  final bool isLoading;
  @override
  final String? error;
  @override
  @JsonKey()
  final int currentPage;
  @override
  @JsonKey()
  final bool hasMore;
  @override
  final String? searchQuery;

  @override
  String toString() {
    return 'StudentsState(students: $students, isLoading: $isLoading, error: $error, currentPage: $currentPage, hasMore: $hasMore, searchQuery: $searchQuery)';
  }

  @override
  bool operator ==(Object other) {
    return identical(this, other) ||
        (other.runtimeType == runtimeType &&
            other is _$StudentsStateImpl &&
            const DeepCollectionEquality().equals(other._students, _students) &&
            (identical(other.isLoading, isLoading) ||
                other.isLoading == isLoading) &&
            (identical(other.error, error) || other.error == error) &&
            (identical(other.currentPage, currentPage) ||
                other.currentPage == currentPage) &&
            (identical(other.hasMore, hasMore) || other.hasMore == hasMore) &&
            (identical(other.searchQuery, searchQuery) ||
                other.searchQuery == searchQuery));
  }

  @override
  int get hashCode => Object.hash(
    runtimeType,
    const DeepCollectionEquality().hash(_students),
    isLoading,
    error,
    currentPage,
    hasMore,
    searchQuery,
  );

  /// Create a copy of StudentsState
  /// with the given fields replaced by the non-null parameter values.
  @JsonKey(includeFromJson: false, includeToJson: false)
  @override
  @pragma('vm:prefer-inline')
  _$$StudentsStateImplCopyWith<_$StudentsStateImpl> get copyWith =>
      __$$StudentsStateImplCopyWithImpl<_$StudentsStateImpl>(this, _$identity);
}

abstract class _StudentsState implements StudentsState {
  const factory _StudentsState({
    final List<Student> students,
    final bool isLoading,
    final String? error,
    final int currentPage,
    final bool hasMore,
    final String? searchQuery,
  }) = _$StudentsStateImpl;

  @override
  List<Student> get students;
  @override
  bool get isLoading;
  @override
  String? get error;
  @override
  int get currentPage;
  @override
  bool get hasMore;
  @override
  String? get searchQuery;

  /// Create a copy of StudentsState
  /// with the given fields replaced by the non-null parameter values.
  @override
  @JsonKey(includeFromJson: false, includeToJson: false)
  _$$StudentsStateImplCopyWith<_$StudentsStateImpl> get copyWith =>
      throw _privateConstructorUsedError;
}
