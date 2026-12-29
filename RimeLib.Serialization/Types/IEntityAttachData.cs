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
	/// EntityAttachData, declared in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
	/// Default of EntityLinkData.LinkName: "AttachToEntity" in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IEntityAttachData :
		IEntityLinkData
	{
		/// <remarks>
		/// PropertyName: 'CString' in Casablanca, Incom, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: "AttachOffset" in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		string PropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoordinateSpace: 'CoordinateModificationData' in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		ICoordinateModificationData? CoordinateSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'OffsetModificationData' in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		IOffsetModificationData? Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRotation: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Morrison, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		bool UseRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDynamicTransformSpaceOffset: 'Boolean' in Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Morrison, Walrus.<br/>
		/// Default: false in Glacier, Incom, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		bool HasDynamicTransformSpaceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
