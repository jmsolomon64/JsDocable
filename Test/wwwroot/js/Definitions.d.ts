interface Test {
  Id: number;
  Age: number;
  Name: string;
  Notes: string;
  MainError: ErrorViewModel;
  OptionalError: ErrorViewModel;
  ListOrErrors: Array<ErrorViewModel>;
  OptionalErrors: Array<ErrorViewModel>;
  OrderedErrors: Record<string, ErrorViewModel>;
  OptionalOrderedErrors: Record<string, ErrorViewModel>;
  LetsAGooooo: string;
}


interface NewTest {
  Id: number;
  Name: string;
}


interface ErrorViewModel {
  RequestId: string;
  ShowRequestId: boolean;
  Test: number;
  TestArrayArray: Array<Array<number>>;
  List: Array<string>;
  ListList: Array<Array<string>>;
  AintNoWayBruh: Record<number, Array<string>>;
}


