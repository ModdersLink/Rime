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
	/// SoundLabelSetupEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoundLabelSetupEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SoundLabelSetupEntityData.AmbienceAssetList, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISoundLabelAmbienceAsset?&gt;: 'SoundLabelAmbienceAsset[]' from Glacier.<br/>
		/// IList&lt;I_type_0xaa570238?&gt;: '_type_0xaa570238[]' from Kingston.<br/>
		/// </remarks>
		public union AmbienceAssetListUnion(IList<ISoundLabelAmbienceAsset?>, IList<I_type_0xaa570238?>);

		/// <remarks>
		/// ImpulseAssetList: 'SoundLabelImpulseAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISoundLabelImpulseAsset?> ImpulseAssetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Grid: 'SoundShapeGridAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISoundShapeGridAsset? Grid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbienceAssetList: 'SoundLabelAmbienceAsset[]' in Glacier, '_type_0xaa570238[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		AmbienceAssetListUnion AmbienceAssetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
