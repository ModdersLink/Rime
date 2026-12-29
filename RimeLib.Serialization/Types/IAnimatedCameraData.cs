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
	/// AnimatedCameraData, declared in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAnimatedCameraData :
		ICameraData
	{
		/// <summary>
		/// The type of AnimatedCameraData.Skeleton, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISkeletonBaseAsset?: 'SkeletonBaseAsset' from Contact.<br/>
		/// ISkeletonAsset?: 'SkeletonAsset' from DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union SkeletonUnion(ISkeletonBaseAsset?, ISkeletonAsset?);

		/// <remarks>
		/// Skeleton: 'SkeletonBaseAsset' in Contact, 'SkeletonAsset' in DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SkeletonUnion Skeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraBone: 'CString' in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string CameraBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovBone: 'CString' in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string FovBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
