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
	/// ExpressionAction, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IExpressionAction :
		IDataContainer
	{
		/// <summary>
		/// The type of ExpressionAction.ActionData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IExpressionActionTreeActionData?: 'ExpressionActionTreeActionData' from Beyond.<br/>
		/// IActionData?: 'ActionData' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		public union ActionDataUnion(IExpressionActionTreeActionData?, IActionData?);

		/// <remarks>
		/// OnEnd: 'FunctionTypeInfoRef' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Madden26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		IFunctionTypeInfoRef OnEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnBegin: 'FunctionTypeInfoRef' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Madden26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		IFunctionTypeInfoRef OnBegin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnUpdate: 'FunctionTypeInfoRef' in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Beyond, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Dingo_1.0.32.5, FC25, FC26, Madden26, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		IFunctionTypeInfoRef OnUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionData: 'ExpressionActionTreeActionData' in Beyond, 'ActionData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ActionDataUnion ActionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8c5720b3: 'FunctionTypeInfoRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Dingo.<br/>
		/// </remarks>
		IFunctionTypeInfoRef _field_0x8c5720b3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1eea0515: 'FunctionTypeInfoRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Dingo.<br/>
		/// </remarks>
		IFunctionTypeInfoRef _field_0x1eea0515
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xda811685: 'FunctionTypeInfoRef' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Dingo.<br/>
		/// </remarks>
		IFunctionTypeInfoRef _field_0xda811685
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
