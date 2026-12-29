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
	/// GameVarReaderEntityData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGameVarReaderEntityData :
		ISyncUpdateClientEntityData
	{
		/// <remarks>
		/// GameVars: 'GameVarSystem' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IGameVarSystem? GameVars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetGameVar: 'GameVarData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IGameVarData? TargetGameVar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAudioJobLookup: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		bool UseAudioJobLookup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
