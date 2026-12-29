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
	/// TargetableObjectData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITargetableObjectData :
		IDataContainer
	{
		/// <remarks>
		/// ExtraDatas: 'TargetableObjectExtraData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ITargetableObjectExtraData?> ExtraDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shape: 'TargetableObjectShapeData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITargetableObjectShapeData? Shape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachment: 'TargetableObjectAttachmentData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITargetableObjectAttachmentData? Attachment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferencePoints: 'TargetableObjectReferencePointData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ITargetableObjectReferencePointData?> ReferencePoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresRaycast: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool RequiresRaycast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
