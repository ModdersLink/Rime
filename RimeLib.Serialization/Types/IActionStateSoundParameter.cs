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
	/// ActionStateSoundParameter, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IActionStateSoundParameter :
		IDataContainer
	{
		/// <summary>
		/// The type of ActionStateSoundParameter.Param, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioGraphParameter?: 'AudioGraphParameter' from Beyond, Glacier.<br/>
		/// IAudioPatchInterfaceValueParameterData?: 'AudioPatchInterfaceValueParameterData' from Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union ParamUnion(IAudioGraphParameter?, IAudioPatchInterfaceValueParameterData?);

		/// <remarks>
		/// Param: 'AudioGraphParameter' in Beyond, Glacier, 'AudioPatchInterfaceValueParameterData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		ParamUnion Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
