from cases.algorithm.binary_search import BinarySearchCase
from cases.algorithm.gcd_sum import GcdSumCase
from cases.algorithm.insertion_sort import InsertionSortCase
from cases.algorithm.max_subarray import MaxSubarrayCase
from cases.basic.field_sum import FieldSumCase
from cases.basic.int_sum import IntSumCase
from cases.basic.odd_count import OddCountCase
from cases.basic.positive_sum import PositiveSumCase
from cases.basic.prefix_sum import PrefixSumCase
from cases.basic.square_sum import SquareSumCase
from cases.language.direct_call import DirectCallCase
from cases.language.foreach_sum import ForeachSumCase
from cases.language.interface_call import InterfaceCallCase
from cases.language.virtual_call import VirtualCallCase
from cases.stdlib.dictionary_lookup import DictionaryLookupCase
from cases.stdlib.list_append import ListAppendCase
from cases.stdlib.list_foreach import ListForeachCase
from cases.stdlib.list_index import ListIndexCase

CASES = {
    "basic.int_sum": IntSumCase,
    "language.virtual_call": VirtualCallCase,
    "algorithm.binary_search": BinarySearchCase,
    "stdlib.list_append": ListAppendCase,
    "basic.positive_sum": PositiveSumCase,
    "basic.field_sum": FieldSumCase,
    "basic.prefix_sum": PrefixSumCase,
    "language.direct_call": DirectCallCase,
    "stdlib.list_index": ListIndexCase,
    "algorithm.insertion_sort": InsertionSortCase,
    "basic.odd_count": OddCountCase,
    "language.foreach_sum": ForeachSumCase,
    "stdlib.list_foreach": ListForeachCase,
    "algorithm.max_subarray": MaxSubarrayCase,
    "basic.square_sum": SquareSumCase,
    "language.interface_call": InterfaceCallCase,
    "stdlib.dictionary_lookup": DictionaryLookupCase,
    "algorithm.gcd_sum": GcdSumCase,
}
