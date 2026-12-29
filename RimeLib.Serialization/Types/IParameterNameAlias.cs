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
	/// ParameterNameAlias, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IParameterNameAlias
	{
		/// <summary>
		/// The type of ParameterNameAlias.ExistingParamNames, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IExistingParamName&gt;: 'ExistingParamName[]' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// IList&lt;string&gt;: 'CString[]' from Kingston.<br/>
		/// </remarks>
		public union ExistingParamNamesUnion(IList<IExistingParamName>, IList<string>);

		/// <remarks>
		/// ParameterAlias: 'GpuGraphParameterBase' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, ParamName: "", Category: "", TypeEditor: null, DocumentationUrl: "", Description: "", ValueType: 0, IntValue: 0, ParamType: 0, NormalizeValue: false, BoolValue: false, ExcludeParametersOnSelection: false } in Beyond, { Value: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TypeEditor: null, ParamName: "", Description: "", Category: "", DocumentationUrl: "", ParamType: 0, ValueType: 3, IntValue: 1, BoolValue: true, _field_0x772709a5: false, _field_0x280b8856: false } in Dingo, { Value: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, Description: "", ParamName: "", TypeEditor: null, Category: "", DocumentationUrl: "", ValueType: 3, ParamType: 0, IntValue: 1, ExcludeParametersOnSelection: false, BoolValue: true, NormalizeValue: false } in Dingo_1.0.32.5, { Value: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, ParamName: "", Category: "", TypeEditor: null, DocumentationUrl: "", Description: "", ValueType: 3, IntValue: 1, ParamType: 0, NormalizeValue: false, BoolValue: true, ExcludeParametersOnSelection: false } in Excalibur, FC25, FC26, Madden25, Madden26, { Value: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TypeEditor: null, ParamName: "", Description: "", Category: "", DocumentationUrl: "", IntValue: 1, ParamType: 0, ValueType: 3, ExcludeParametersOnSelection: false, NormalizeValue: false, BoolValue: true } in Glacier, { Value: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, ParamName: "", TypeEditor: null, DocumentationUrl: "", Description: "", Category: "", ParamType: 0, ValueType: 3, IntValue: 1, NormalizeValue: false, BoolValue: true } in Kingston, { Value: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, DocumentationUrl: "", TypeEditor: null, ParamName: "", Category: "", Description: "", ParamType: 0, IntValue: 1, ValueType: 3, NormalizeValue: false, ExcludeParametersOnSelection: false, BoolValue: true } in Morrison.<br/>
		/// </remarks>
		IGpuGraphParameterBase ParameterAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExistingParamNames: 'ExistingParamName[]' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'CString[]' in Kingston.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ExistingParamNamesUnion ExistingParamNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
