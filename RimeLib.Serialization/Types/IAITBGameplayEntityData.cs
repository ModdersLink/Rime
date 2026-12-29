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
	/// AITBGameplayEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAITBGameplayEntityData :
		IEntityData
	{
		/// <remarks>
		/// AiBodyScaleDataCollection: 'AiBodyScaleDataCollection' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAiBodyScaleDataCollection? AiBodyScaleDataCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimarySceneOpMatrix: 'AntRef' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { AssetRef: null } in FC25, FC26.<br/>
		/// </remarks>
		IAntRef PrimarySceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondarySceneOpMatrix: 'AntRef' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { AssetRef: null } in FC25, FC26.<br/>
		/// </remarks>
		IAntRef SecondarySceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
