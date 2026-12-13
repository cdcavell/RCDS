"""Deterministic finite sanity checks for RCDS-005 obligations P1-P3, P5 and P6.

This artifact illustrates finite truncations only. It neither proves nor verifies any
infinite-dimensional claim in RCDS-005. Run it with Python's standard library:

    python docs/investigations/RCDS-005-finite-checks.py
"""

from __future__ import annotations

import itertools
import json
import math
from collections.abc import Iterable, Iterator, Sequence
from typing import Any


ALPHABET = (-1, 0, 1)
MAX_DIMENSION = 6
NORM_SQUARED_TOLERANCE = 1e-12

Vector = tuple[int, ...]
SplitVector = tuple[Vector, Vector]


def finite_vectors(dimension: int) -> Iterator[Vector]:
    """Enumerate the fixed finite input set for one dimension."""

    yield from itertools.product(ALPHABET, repeat=dimension)


def split(vector: Sequence[int]) -> SplitVector:
    """Finite D8 even/odd split u_N."""

    return tuple(vector[0::2]), tuple(vector[1::2])


def interleave(even: Sequence[int], odd: Sequence[int]) -> Vector:
    """Finite D8 interleaving J_N for matched component lengths."""

    if len(even) not in {len(odd), len(odd) + 1}:
        raise ValueError("even length must equal odd length or exceed it by one")

    result: list[int] = []
    for index, even_value in enumerate(even):
        result.append(even_value)
        if index < len(odd):
            result.append(odd[index])
    return tuple(result)


def norm_squared(vector: Iterable[int]) -> int:
    """Euclidean squared norm, kept integral on the fixed input alphabet."""

    return sum(value * value for value in vector)


def coordinatewise_le(left: Sequence[int], right: Sequence[int]) -> bool:
    """D5 coordinatewise order on equal-length finite vectors."""

    return len(left) == len(right) and all(x <= y for x, y in zip(left, right))


def product_coordinatewise_le(left: SplitVector, right: SplitVector) -> bool:
    """D5 product of the coordinatewise orders."""

    return coordinatewise_le(left[0], right[0]) and coordinatewise_le(left[1], right[1])


def lexicographic_le(left: Sequence[int], right: Sequence[int]) -> bool:
    """D5 lexicographic order on equal-length finite vectors."""

    if len(left) != len(right):
        raise ValueError("lexicographic comparison requires equal lengths")
    return tuple(left) <= tuple(right)


def product_lexicographic_le(left: SplitVector, right: SplitVector) -> bool:
    """D5 first-factor-first lexicographic product order."""

    if left[0] == right[0]:
        return lexicographic_le(left[1], right[1])
    return lexicographic_le(left[0], right[0])


def restrict(vector: Sequence[int], indices: Sequence[int]) -> Vector:
    """Finite coordinate observation on the specified indices."""

    return tuple(vector[index] for index in indices)


def unit_vector(dimension: int, index: int) -> Vector:
    """The finite counterpart of e_index in R^dimension."""

    return tuple(1 if coordinate == index else 0 for coordinate in range(dimension))


def witness_payload(left: Vector, right: Vector) -> dict[str, Any]:
    """Serialize an order counterexample and both of its splits."""

    return {
        "left": list(left),
        "right": list(right),
        "split_left": [list(part) for part in split(left)],
        "split_right": [list(part) for part in split(right)],
    }


def run_checks() -> dict[str, Any]:
    """Run the fixed exhaustive checks and return a stable JSON-compatible report."""

    dimensions = range(MAX_DIMENSION + 1)
    vector_cases = 0
    product_cases = 0
    coordinatewise_pair_cases = 0
    prefix_counterexample_cases = 0
    proper_coordinate_subset_cases = 0
    max_norm_squared_residual = 0.0
    lexicographic_preservation_witness: dict[str, Any] | None = None
    lexicographic_reflection_witness: dict[str, Any] | None = None

    for dimension in dimensions:
        vectors = list(finite_vectors(dimension))
        vector_cases += len(vectors)

        for vector in vectors:
            even, odd = split(vector)

            # P1 (finite illustration): both split components are finite vectors.
            expected_lengths = ((dimension + 1) // 2, dimension // 2)
            if (len(even), len(odd)) != expected_lengths:
                raise AssertionError("P1 finite split length check failed")
            if not all(math.isfinite(value) for value in even + odd):
                raise AssertionError("P1 finite component check failed")

            # P2: the D3 Euclidean direct-sum norm identity.
            residual = abs(norm_squared(vector) - norm_squared(even) - norm_squared(odd))
            max_norm_squared_residual = max(max_norm_squared_residual, float(residual))
            if residual > NORM_SQUARED_TOLERANCE:
                raise AssertionError("P2 finite norm-squared identity failed")

            # P3, domain side: J_N(u_N(x)) = x.
            if interleave(even, odd) != vector:
                raise AssertionError("P3 finite domain round trip failed")

        even_dimension = (dimension + 1) // 2
        odd_dimension = dimension // 2
        for even in finite_vectors(even_dimension):
            for odd in finite_vectors(odd_dimension):
                product_cases += 1
                # P3, product side: u_N(J_N(y,z)) = (y,z).
                if split(interleave(even, odd)) != (even, odd):
                    raise AssertionError("P3 finite product round trip failed")

        # P5: exhaustive order checks on the fixed alphabet.
        for left in vectors:
            for right in vectors:
                coordinatewise_pair_cases += 1
                input_order = coordinatewise_le(left, right)
                split_order = product_coordinatewise_le(split(left), split(right))
                if input_order != split_order:
                    raise AssertionError("P5 coordinatewise equivalence failed")

                input_lex_order = lexicographic_le(left, right)
                split_lex_order = product_lexicographic_le(split(left), split(right))
                if (
                    input_lex_order
                    and not split_lex_order
                    and lexicographic_preservation_witness is None
                ):
                    lexicographic_preservation_witness = witness_payload(left, right)
                if (
                    split_lex_order
                    and not input_lex_order
                    and lexicographic_reflection_witness is None
                ):
                    lexicographic_reflection_witness = witness_payload(left, right)

        # P6: every proper prefix loses a coordinate in finite dimension.
        zero = (0,) * dimension
        for prefix_length in range(dimension):
            omitted = prefix_length
            witness = unit_vector(dimension, omitted)
            if restrict(zero, tuple(range(prefix_length))) != restrict(
                witness, tuple(range(prefix_length))
            ):
                raise AssertionError("P6 prefix collision check failed")
            prefix_counterexample_cases += 1

        # P6: every proper coordinate subfamily has an explicit collision.
        all_indices = tuple(range(dimension))
        for subset_size in range(dimension):
            for indices in itertools.combinations(all_indices, subset_size):
                omitted = next(index for index in all_indices if index not in indices)
                witness = unit_vector(dimension, omitted)
                if restrict(zero, indices) != restrict(witness, indices):
                    raise AssertionError("P6 coordinate-subfamily collision check failed")
                proper_coordinate_subset_cases += 1

        # The full finite family recovers R^N; this is a boundary, not evidence
        # that a fixed finite family recovers an infinite sequence.
        observed = {restrict(vector, all_indices) for vector in vectors}
        if len(observed) != len(vectors):
            raise AssertionError("P6 full finite coordinate family was not injective")

    if lexicographic_preservation_witness is None:
        raise AssertionError("P5 search found no lexicographic preservation counterexample")
    if lexicographic_reflection_witness is None:
        raise AssertionError("P5 search found no lexicographic reflection counterexample")

    return {
        "artifact": "RCDS-005 finite computational sanity checks",
        "classification": "computational finding",
        "inputs": {
            "alphabet": list(ALPHABET),
            "dimensions": [0, MAX_DIMENSION],
            "enumeration": "exhaustive",
            "random_seed": None,
            "norm_squared_tolerance": NORM_SQUARED_TOLERANCE,
        },
        "results": {
            "P1": {
                "finite_split_membership_cases": vector_cases,
                "counterexamples": 0,
            },
            "P2": {
                "direct_sum_norm_squared_cases": vector_cases,
                "max_norm_squared_residual": max_norm_squared_residual,
                "counterexamples": 0,
            },
            "P3": {
                "domain_round_trip_cases": vector_cases,
                "product_round_trip_cases": product_cases,
                "counterexamples": 0,
            },
            "P5": {
                "coordinatewise_order_pair_cases": coordinatewise_pair_cases,
                "coordinatewise_counterexamples": 0,
                "lexicographic_preservation_counterexample": lexicographic_preservation_witness,
                "lexicographic_reflection_counterexample": lexicographic_reflection_witness,
            },
            "P6": {
                "proper_prefix_collision_cases": prefix_counterexample_cases,
                "proper_coordinate_subfamily_collision_cases": proper_coordinate_subset_cases,
                "full_finite_coordinate_family_injective_dimensions": MAX_DIMENSION + 1,
            },
        },
        "limitations": [
            "Only finite vectors over the fixed alphabet were checked.",
            "Passing checks do not prove or verify an infinite-dimensional obligation.",
            "In R^N the full N-coordinate family recovers the vector; this does not "
            "provide a fixed finite family that recovers an element of l2.",
        ],
        "status": "passed",
    }


if __name__ == "__main__":
    print(json.dumps(run_checks(), indent=2, sort_keys=True))
