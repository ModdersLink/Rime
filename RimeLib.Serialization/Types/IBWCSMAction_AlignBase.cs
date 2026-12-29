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
	/// BWCSMAction_AlignBase, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_AlignBase :
		IBWCSMAction
	{
		/// <remarks>
		/// SourceEntity: 'EntityProvider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IEntityProvider? SourceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignmentOffset: 'LinearTransform' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		ILinearTransform AlignmentOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'TransformProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ITransformProvider? TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceBoneIndex: 'IntegerProvider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IIntegerProvider? SourceBoneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceAnimatable: 'Int32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		int SourceAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignXZOnly: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool AlignXZOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceTarget: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool FaceTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinuouslyUpdateTarget: 'Boolean' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		bool ContinuouslyUpdateTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetEntity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? TargetEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetAnimatable: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		int TargetAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetBoneIndex: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? TargetBoneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldAlignTransform: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? WorldAlignTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIsAnimatable: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool TargetIsAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
