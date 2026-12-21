interface Class1 {
  Name: string;
  Id: number;
  IsGood: boolean;
  Rate: number;
}


interface Class2 {
  Name: string;
  Id: number;
  IsGood: boolean;
  Rate: number;
  Test: Class1;
}


interface Class3 {
  Item: Class1;
  ComplexList: Array<Class2>;
  BasicList: Array<number>;
  BasicArray: Array<string>;
  ComplexArray: Array<Class2>;
  Dict: Record<string, string>;
}


