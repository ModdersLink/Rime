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
	/// BeyondMapFloorData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondMapFloorData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FloorRooms: 'BeyondMapFloorRoomData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBeyondMapFloorRoomData> FloorRooms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloorAnchorMarkupShapes: 'BaseShapeData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBaseShapeData?> FloorAnchorMarkupShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloorLayout: 'SpatialPrefabBlueprint' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ISpatialPrefabBlueprint? FloorLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloorWorldAnchorTag: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong FloorWorldAnchorTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloorName: 'BWLocalizedStringReference' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { StringId: 0 } in Beyond.<br/>
		/// </remarks>
		IBWLocalizedStringReference FloorName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
