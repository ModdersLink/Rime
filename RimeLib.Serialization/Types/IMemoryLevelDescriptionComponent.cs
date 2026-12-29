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
	/// MemoryLevelDescriptionComponent, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IMemoryLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterBaseAtlasWidth, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterBaseAtlasWidthUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterBaseAtlasHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterBaseAtlasHeightUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterBaseAtlasMipmapCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterBaseAtlasMipmapCountUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterNormalAtlasWidth, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterNormalAtlasWidthUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterNormalAtlasHeight, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterNormalAtlasHeightUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <summary>
		/// The type of MemoryLevelDescriptionComponent.EmitterNormalAtlasMipmapCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPlatformScalableInt: 'PlatformScalableInt' from Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IQualityScalableInt: 'QualityScalableInt' from DAI.<br/>
		/// </remarks>
		public union EmitterNormalAtlasMipmapCountUnion(IPlatformScalableInt, IQualityScalableInt);

		/// <remarks>
		/// TextureStreamingPoolSize: 'PlatformScalableInt' in Casablanca, Contact, Dingo_1.0.32.5, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Dingo_1.0.32.5, Genesis, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt TextureStreamingPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshStreamingPoolSize: 'PlatformScalableInt' in Casablanca, Contact, Dingo_1.0.32.5, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, Dingo_1.0.32.5, Genesis, PVZGW2, Pamplona, Talladega, Tunguska, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt MeshStreamingPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterBaseAtlasWidth: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterBaseAtlasWidthUnion EmitterBaseAtlasWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterBaseAtlasHeight: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterBaseAtlasHeightUnion EmitterBaseAtlasHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterBaseAtlasMipmapCount: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterBaseAtlasMipmapCountUnion EmitterBaseAtlasMipmapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterNormalAtlasWidth: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterNormalAtlasWidthUnion EmitterNormalAtlasWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterNormalAtlasHeight: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterNormalAtlasHeightUnion EmitterNormalAtlasHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmitterNormalAtlasMipmapCount: 'PlatformScalableInt' in Casablanca, Contact, Genesis, Havana, Incom, Jupiter, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact, DAI, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1, Android: -1, iOS: -1, OSX: -1, Linux: -1 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in DAI, { Default: -1, Xenon: -1, Ps3: -1, Gen4a: -1, Gen4b: -1 } in Havana, Jupiter, PVZGW1, Warsaw, { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		EmitterNormalAtlasMipmapCountUnion EmitterNormalAtlasMipmapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePoolSize: 'Int32' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int TexturePoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePoolSizeXenon: 'Int32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int TexturePoolSizeXenon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePoolSizePs3: 'Int32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int TexturePoolSizePs3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizePs3: 'Int32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int MeshPoolSizePs3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizePs3Cell: 'Int32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int MeshPoolSizePs3Cell
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizeXenon: 'Int32' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		int MeshPoolSizeXenon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightPrefilteredCookieHeight: 'PlatformScalableInt' in Dingo, Dingo_1.0.32.5, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Talladega.<br/>
		/// Default: { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt LightPrefilteredCookieHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x279209b9: 'PlatformScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		IPlatformScalableInt _field_0x279209b9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x41f06b91: 'PlatformScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		IPlatformScalableInt _field_0x41f06b91
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5743efb9: 'PlatformScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		IPlatformScalableInt _field_0x5743efb9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightPrefilteredCookieWidth: 'PlatformScalableInt' in Dingo, Dingo_1.0.32.5, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Talladega.<br/>
		/// Default: { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt LightPrefilteredCookieWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9b397a92: 'PlatformScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		IPlatformScalableInt _field_0x9b397a92
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa4743382: 'PlatformScalableInt' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// </remarks>
		IPlatformScalableInt _field_0xa4743382
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCookieAtlasMipmapCount: 'PlatformScalableInt' in Dingo_1.0.32.5, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt LightCookieAtlasMipmapCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCookieAtlasWidth: 'PlatformScalableInt' in Dingo_1.0.32.5, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt LightCookieAtlasWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LightCookieAtlasHeight: 'PlatformScalableInt' in Dingo_1.0.32.5, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Xenon: -1, Ps3: -1, Gen4a: -1, iOS: -1, Default: -1, Gen4b: -1, OSX: -1, Android: -1, Linux: -1, Nx: -1 } in PVZGW3, { Nx: -1, Gen4a: -1, Linux: -1, Ps3: -1, iOS: -1, Android: -1, Xenon: -1, Gen4b: -1, OSX: -1, Default: -1 } in Roboto, { Ios: -1, Default: -1, Stadia: -1, Osx: -1, Xb1: -1, Ps5: -1, Xbsx: -1, Nx: -1, Ps4: -1, Android: -1, Linux: -1 } in Talladega.<br/>
		/// </remarks>
		IPlatformScalableInt LightCookieAtlasHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XenonMeshPoolBias: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -0.03 in NFS12.<br/>
		/// </remarks>
		float XenonMeshPoolBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSize: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int MeshPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPs3CellPoolSize: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int MeshPs3CellPoolSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainStackAllocatorSize: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: -1 in NFS12.<br/>
		/// </remarks>
		int TerrainStackAllocatorSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePoolSizeGen4a: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1 in Warsaw.<br/>
		/// </remarks>
		int TexturePoolSizeGen4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TexturePoolSizeGen4b: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1 in Warsaw.<br/>
		/// </remarks>
		int TexturePoolSizeGen4b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizePC: 'QualityScalableInt' in Warsaw.<br/>
		/// Flags: Blittable in Warsaw.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Warsaw.<br/>
		/// </remarks>
		IQualityScalableInt MeshPoolSizePC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizeGen4a: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1 in Warsaw.<br/>
		/// </remarks>
		int MeshPoolSizeGen4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshPoolSizeGen4b: 'Int32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: -1 in Warsaw.<br/>
		/// </remarks>
		int MeshPoolSizeGen4b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
