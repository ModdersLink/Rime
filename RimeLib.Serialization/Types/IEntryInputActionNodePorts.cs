///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// EntryInputActionNodePorts, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IEntryInputActionNodePorts
	{
		/// <summary>
		/// The type of EntryInputActionNodePorts.IsDownPort, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IExpressionRegister: 'ExpressionRegister' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union IsDownPortUnion(uint, IExpressionRegister);

		/// <summary>
		/// The type of EntryInputActionNodePorts.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union ActionUnion(EntryInputAction, int);

		/// <summary>
		/// The type of EntryInputActionNodePorts.LevelPort, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IExpressionRegister: 'ExpressionRegister' from Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union LevelPortUnion(uint, IExpressionRegister);

		/// <remarks>
		/// IsDownPort: 'UInt32' in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'ExpressionRegister' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, { page: 4294967295, Offset: 4294967295 } in Dingo_1.0.32.5, { page: 0, offset: 0 } in FC26, Madden26, { Offset: 4294967295, page: 4294967295 } in Glacier.<br/>
		/// </remarks>
		IsDownPortUnion IsDownPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EntryInputAction' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -442021152 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelPort: 'UInt32' in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'ExpressionRegister' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, { page: 4294967295, Offset: 4294967295 } in Dingo_1.0.32.5, { page: 4294967295, offset: 4294967295 } in FC26, Madden26, { Offset: 4294967295, page: 4294967295 } in Glacier.<br/>
		/// </remarks>
		LevelPortUnion LevelPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf5b99876: 'ExpressionRegister' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { page: 4294967295, Offset: 4294967295 } in Dingo.<br/>
		/// </remarks>
		IExpressionRegister _field_0xf5b99876
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xee49c00a: 'ExpressionRegister' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { page: 4294967295, Offset: 4294967295 } in Dingo.<br/>
		/// </remarks>
		IExpressionRegister _field_0xee49c00a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
