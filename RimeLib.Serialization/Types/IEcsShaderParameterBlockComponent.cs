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
	/// EcsShaderParameterBlockComponent, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IEcsShaderParameterBlockComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Parameters: 'EcsPropertyBagEdit' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Values: null, EditType: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		IEcsPropertyBagEdit Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsParameters: 'EcsEsPropertyBagEdit' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Values: null, EditType: 0 } in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IEcsEsPropertyBagEdit EsParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ESParameters: 'EcsEsPropertyBagEdit' in FC26, Madden26.<br/>
		/// Flags: none in FC26, Madden26.<br/>
		/// Default: { Values: null, EditType: 0 } in FC26.<br/>
		/// </remarks>
		IEcsEsPropertyBagEdit ESParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Handle: 'ShaderParameterBlockHandle' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		IShaderParameterBlockHandle Handle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
